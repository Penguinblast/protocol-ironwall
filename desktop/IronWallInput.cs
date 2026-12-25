using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TowerDefense.Hero;

// Desktop player input. A camera packet never generates system mouse/keyboard events.
public sealed class IronWallInput : BaseInput
{
    public static readonly string Mode = Environment.GetEnvironmentVariable("IW_MODE") ?? "keyboard";
    public static bool LeapMode => Mode == "leap";
    public static bool CameraMode => Mode == "webcam";
    static IronWallInput instance;
    static CameraSwitcher cameraRig;
    static bool Pilot => cameraRig && cameraRig.isUsingHeroCamera;
    static AsyncOperation loading;
    static float loadStart;
    static TowerDefense.Hero.Skills.ElectricBallSkill electric;
    public static bool Assist { get { Read(); return CameraMode && !Pilot && (active || previous) && !fallback; } }
    int vProgress;
    const float DeadZone=.12f;
    static bool active, held, previous, toggle, pulse, firing, flame;
    static Vector2 aim, clickAt;
    static int processed = -1;
    static bool fallback;
    static int clickFrame=-30;
    UdpClient socket;
    string token;
    float lastPacket = -10, nextHeartbeat;
    int sequence = -1, clicks, switches, pulses;
    bool synced, tracked;
    bool lastPilot;
    EventSystem bound;
    static bool Focused => Application.isFocused && !fallback;

    public static void Boot()
    {
        if (instance) return;
        var host = new GameObject("IronWall Desktop Controls");
        DontDestroyOnLoad(host);
        instance = host.AddComponent<IronWallInput>();
        Debug.Log("[IronWall] input=" + Mode);
        if (CameraMode) instance.Connect();
        SceneManager.sceneLoaded += instance.OnScene;
    }

    public static void Bind(CameraSwitcher rig)
    {
        Boot();
        cameraRig = rig;
        electric = rig.heroObject ? rig.heroObject.GetComponentInChildren<TowerDefense.Hero.Skills.ElectricBallSkill>(true) : null;
    }

    public static void Load(string sceneName)
    {
        if (loading != null && !loading.isDone) return;
        Boot();
        loadStart=Time.realtimeSinceStartup;
        loading=SceneManager.LoadSceneAsync(sceneName);
    }

    void OnScene(Scene scene, LoadSceneMode loadMode)
    {
        if (loading != null)
            Debug.Log("[IronWall] " + scene.name + " loaded in " + Mathf.RoundToInt((Time.realtimeSinceStartup-loadStart)*1000) + " ms");
        loading=null;
        if (!LeapMode) foreach (var provider in FindObjectsOfType<Leap.LeapProvider>()) provider.enabled = false;
        if (LeapMode && ViewStateManager.CurrentView != 0) ViewStateManager.ToggleView();
        synced = false;
        active = held = previous = toggle = pulse = firing = flame = false;
        vProgress=0;
        bound = null;
        Debug.Log("[IronWall] scene=" + scene.name + " rig=" + (cameraRig != null));
    }

    void Connect()
    {
        int port;
        token = Environment.GetEnvironmentVariable("IW_SESSION");
        if (string.IsNullOrEmpty(token) || !int.TryParse(Environment.GetEnvironmentVariable("IW_PORT"),out port)) return;
        try {
            socket = new UdpClient(new IPEndPoint(IPAddress.Loopback,0));
            socket.Connect(IPAddress.Loopback,port);
        } catch(SocketException e) { Debug.LogWarning(e.Message); Disconnect(); }
    }

    void Disconnect() { socket?.Close(); socket=null; }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        SceneManager.sceneLoaded -= OnScene;
        Disconnect();
    }

    void Update()
    {
        if (!CameraMode) return;
        if (EventSystem.current && bound != EventSystem.current)
        {
            var module=EventSystem.current.GetComponent<StandaloneInputModule>();
            if(module) { module.inputOverride=this; bound=EventSystem.current; }
        }
        Read();
    }

    static void Read()
    {
        if(!CameraMode || !instance || processed==Time.frameCount) return;
        processed=Time.frameCount;
        if(Input.GetKeyDown(KeyCode.F8)) fallback=!fallback;
        previous=held;
        toggle=pulse=firing=held=false;
        instance.Poll();
    }

    void Poll()
    {
        var now=Time.realtimeSinceStartup;
        if(socket==null) return;
        try {
            if(now>=nextHeartbeat || lastPilot!=Pilot) {
                lastPilot=Pilot;
                byte[] hello=Encoding.ASCII.GetBytes(token+(Pilot?",pilot":",command"));
                socket.Send(hello,hello.Length);
                nextHeartbeat=now+.4f;
            }
            IPEndPoint endpoint=null;
            bool acceptEdges=synced && Focused && now-lastPacket<.35f;
            for(int n=0;n<512 && socket.Available>0;n++)
            {
                var bytes=socket.Receive(ref endpoint);
                if(bytes.Length>160)continue;
                var fields=Encoding.ASCII.GetString(bytes).Split(',');
                if((fields.Length!=10 && fields.Length!=11) || fields[0]!=token || fields[2]!="frame")continue;
                int seq,x,y,c,s,p;
                if(!int.TryParse(fields[1],out seq)||seq<=sequence||
                    !int.TryParse(fields[4],out x)||!int.TryParse(fields[5],out y)||
                    !int.TryParse(fields[6],out c)||!int.TryParse(fields[7],out s)||
                    !int.TryParse(fields[9],out p)) continue;
                sequence=seq;
                tracked=fields[3]=="1";
                flame=fields[8]=="1";
                vProgress=0;
                if(fields.Length==11) int.TryParse(fields[10],out vProgress);
                if(tracked) aim=new Vector2(Mathf.Clamp01((x*.0001f-.10f)/.80f),Mathf.Clamp01((.9f-y*.0001f)/.80f));
                if(acceptEdges) {
                    toggle |= s!=switches;
                    if (c!=clicks && tracked) { firing=true; clickAt=aim; }
                    pulse |= p!=pulses && tracked;
                }
                clicks=c;switches=s;pulses=p;
                synced=Focused;
                lastPacket=now;
            }
        } catch(SocketException) { synced=false;lastPacket=-10; }
        active=Focused && now-lastPacket<.35f && tracked;
        if(!active) flame=false;
        if(!Focused || now-lastPacket>=.35f) synced=false;
        if(toggle) { firing=false; pulse=false; }
        if(firing && active && !Pilot) {
            clickFrame=Time.frameCount;
            held=true;
        }
    }

    public static bool Switch { get { Read(); return toggle; } }
    public static bool Missile { get { Read(); return firing && Pilot && active; } }
    public static bool Pulse { get { Read(); return pulse && Pilot && active; } }
    public static bool Flame { get { Read(); return flame && Pilot && active; } }
    public static bool Click { get { Read(); return held; } }
    public static Vector3 Position {
        get {
            Read();
            if(!CameraMode || Pilot || (!active && !previous)) return Input.mousePosition;
            var p=(held||previous)?clickAt:aim;
            return new Vector3(p.x*Screen.width,p.y*Screen.height,0);
        }
    }
    public override bool mousePresent => CameraMode || base.mousePresent;
    public override Vector2 mousePosition => Position;
    public override bool GetMouseButtonDown(int i) => (i==0 && Click && !previous) || base.GetMouseButtonDown(i);
    public override bool GetMouseButtonUp(int i) { Read();return (i==0 && previous && !held) || base.GetMouseButtonUp(i); }
    public override bool GetMouseButton(int i) => (i==0 && Click) || base.GetMouseButton(i);

    public static void Drive(CameraSwitcher rig)
    {
        if(!rig.isUsingHeroCamera || !rig.heroObject || LeapMode || !Application.isFocused || Time.timeScale==0) return;
        Read();
        var hero=rig.heroObject.transform;
        // Some scenes have no PlayerInput on the mech. Keep WASD available there as well.
        bool native=rig.heroObject.GetComponentInChildren<UnityEngine.InputSystem.PlayerInput>()!=null
                    && rig.heroObject.GetComponentInChildren<StarterAssets.FirstPersonController>()!=null;
        float x=0,z=0;
        if(!native) {
            x=(Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0);
            z=(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0);
        }
        if(CameraMode && active && !flame){
            float offset=aim.x-.5f;
            float amount=Mathf.Clamp01((Mathf.Abs(offset)-DeadZone)*4f);
            hero.Rotate(0,Mathf.Sign(offset)*amount*95*Time.deltaTime,0);
            if(aim.y>.73f)z=1;
            if(aim.y<.2f)z=-1;
        }
        var delta=Vector3.ClampMagnitude(hero.forward*z+hero.right*x,1)*Time.deltaTime*5;
        if(delta.sqrMagnitude>0){
            var motor=rig.heroObject.GetComponent<CharacterController>();
            if(motor && motor.enabled)motor.Move(delta);
            else hero.position+=delta;
        }
    }

    void OnGUI()
    {
        if(loading!=null && !loading.isDone) {
            float left=(Screen.width-300)*.5f, top=(Screen.height-64)*.5f;
            GUI.Box(new Rect(left,top,300,64),"IRONWALL     /     LOADING");
            var color=GUI.color;
            GUI.color=new Color(1,.64f,.18f);
            GUI.DrawTexture(new Rect(left+16,top+40,268*Mathf.Clamp01(loading.progress/.9f),4),Texture2D.whiteTexture);
            GUI.color=color;
            return;
        }
        if(!CameraMode) return;
        string status=fallback?"MOUSE":Time.realtimeSinceStartup-lastPacket>.35f?"OFFLINE":!tracked?"SHOW HAND":"TRACKING";
        GUI.Box(new Rect(12,Screen.height-35,252,26),"CAM  /  "+status+"    |    F8   Mouse");
        if(Pilot && !fallback) {
            string direction=!active || flame?"--":aim.x < .5f-DeadZone?"< LEFT":aim.x > .5f+DeadZone?"RIGHT >":"CENTER";
            string skill=!electric?"--":!electric.IsReady?electric.CooldownRemaining.ToString("0.0")+" s":
                active && vProgress>0?(vProgress>=100?"RELEASE":vProgress+"%"):"READY";
            GUI.Box(new Rect(12,Screen.height-64,252,26),direction+"     |     V   "+skill);
        }
        if(!active || Pilot)return;
        Vector3 pt=Position;
        var old=GUI.color;
        GUI.color=Time.frameCount-clickFrame<7 ? Color.green : new Color(1,.64f,.18f);
        GUI.DrawTexture(new Rect(pt.x-12,Screen.height-pt.y-2,24,4),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(pt.x-2,Screen.height-pt.y-12,4,24),Texture2D.whiteTexture);
        GUI.color=old;
    }
}
