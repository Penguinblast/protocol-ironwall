"""Prepare a player compile from the matching original Tuanjie project, leaving it untouched."""
from pathlib import Path
import sys,re
root,out=map(lambda s:Path(s).resolve(),sys.argv[1:3])
here=Path(__file__).resolve().parent
out.mkdir(parents=True,exist_ok=True)
rsp=root/'Library/Bee/artifacts/1900b0aP.dag/Assembly-CSharp.rsp'
opts=[]
def copy(p,s):
 dest=out/p.name
 dest.write_text(s,encoding='utf8')
 return '"'+dest.as_posix()+'"'
for line in rsp.read_text(encoding='utf-8-sig').splitlines():
 if line.startswith(('-out:','-refout:','/additionalfile:','-analyzer:')):continue
 if line.startswith('-r:"'):
  path=root/line[4:-1]
  assert path.exists(),path
  line='-r:"'+path.as_posix()+'"'
 if line.startswith('"Assets/'):
  p=root/line[1:-1]
  assert p.exists(),p
  line='"'+p.as_posix()+'"'
  n=p.name
  if n in ['LeftController.cs','RighthandDetector.cs','HandFollowCamera.cs','SkillController.cs','Viewmanager.cs']:continue
  edits={
   'getXY.cs':[('Debug.Log($"starter assets input -> {inputs.move}");','')],
   'LevelSelectButton.cs':[('SceneManager.LoadScene(', 'IronWallInput.Load(')],
   'SceneLoader.cs':[('SceneManager.LoadScene(', 'IronWallInput.Load(')],
   'EndGameScreen.cs':[('SceneManager.LoadScene(', 'IronWallInput.Load('),
     ('m_LevelManager.levelCompleted -= Victory;', 'if (!m_LevelManager) return;\n            m_LevelManager.levelCompleted -= Victory;')],
   'HealthVisualizer.cs':[
     ('m_CameraToFace = UnityEngine.Camera.main.transform;', 'm_CameraToFace = UnityEngine.Camera.main?.transform;'),
     ('Vector3 direction = m_CameraToFace.transform.forward;', '''if (!m_CameraToFace || !m_CameraToFace.gameObject.activeInHierarchy)
            {
                m_CameraToFace = UnityEngine.Camera.main?.transform;
                if (!m_CameraToFace) return;
            }
            Vector3 direction = m_CameraToFace.forward;''')],
   'GameUI.cs':[
     ('public class GameUI :', 'public partial class GameUI :'),
     ('// Raycast onto placement layer','if (IronWallInput.Assist && !pointer.overUI && TryAssist(pointer)) return;\n            // Raycast onto placement layer'),
     ('public void BuyTower(UIPointer pointer)\n\t\t{','''public void BuyTower(UIPointer pointer)
        {
            if (IronWallInput.Assist && isBuilding && m_CurrentTower != null)
            {
                if (!pointer.overUI && TryAssist(pointer) && IsValidPurchase()) BuyTower();
                return;
            }''')],
   'TowerDefenseMainMenu.cs':[('ShowTitleScreen();','IronWallInput.Boot();\n            ShowTitleScreen();')],
   'CameraSwitcher.cs':[('isUsingHeroCamera = false;', 'IronWallInput.Bind(this);\n            isUsingHeroCamera = false;',1),
     ('if (UnityEngine.Input.GetKeyDown(toggleKey))','IronWallInput.Drive(this);\n            if (UnityEngine.Input.GetKeyDown(toggleKey) || IronWallInput.Switch)'),
     ('isUsingHeroCamera = !isUsingHeroCamera;','isUsingHeroCamera = !isUsingHeroCamera;\n            if (ViewStateManager.CurrentView != (isUsingHeroCamera ? 1 : 0)) ViewStateManager.ToggleView();')],
   'HeroAttack.cs':[('UnityEngine.Input.GetButtonDown("Fire1")','(UnityEngine.Input.GetButtonDown("Fire1") || IronWallInput.Missile)')],
   'HeroSkill.cs':[('UnityEngine.Input.GetKeyDown(activationKey)','(UnityEngine.Input.GetKeyDown(activationKey) || (activationKey==KeyCode.J && IronWallInput.Pulse))')],
   'FlamethrowerSkill.cs':[('UnityEngine.Input.GetKey(activationKey)','(UnityEngine.Input.GetKey(activationKey) || IronWallInput.Flame)')],
   'KeyboardMouseInput.cs':[('UnityInput.mousePosition','IronWallInput.Position')],
   'MouseScroll.cs':[('UnityInput.mousePosition','IronWallInput.Position')],
   'InputController.cs':[('if (UnityInput.mousePresent)', 'if (UnityInput.mousePresent || IronWallInput.CameraMode)'),('UnityInput.mousePosition','IronWallInput.Position'),('if (UnityInput.GetMouseButton(i))','if (UnityInput.GetMouseButton(i) || (i==0 && IronWallInput.Click))')],
   'TowerDefenseKeyboardMouseInput.cs':[('if (count < 10 &&','if (towerLibraryCount >= 10 &&')]
  }
  if n in edits and ('/TowerDefenseTemplate/Scripts/' in line or n=='getXY.cs'):
   s=p.read_text(encoding='utf-8-sig')
   for sub in edits[n]:
    assert sub[0] in s,(n,sub)
    s=s.replace(*sub)
   line=copy(p,s)
 opts.append(line)
for p in (here.parent/'source').glob('*.cs'):
 s=p.read_text(encoding='utf-8-sig')
 if 'void Update()' in s:
  s=s.replace('void Update()\n    {','void Update()\n    {\n        if (!IronWallInput.LeapMode) return;')
 if p.name=='RightHandGKey.cs':
  s=s.replace('        ViewStateManager.ToggleView();','        // CameraSwitcher updates skill gating when the actual view changes.')
 opts.append(copy(p,s))
opts.append('"'+(here/'IronWallInput.cs').as_posix()+'"')
opts.append('"'+(here/'PlacementAssist.cs').as_posix()+'"')
(out/'game.rsp').write_text('\n'.join(opts)+'\n',encoding='utf8')
