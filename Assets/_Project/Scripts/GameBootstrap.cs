using System;
using System.Linq;
using GreenFields.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static GreenFields.Art;

namespace GreenFields
{
    public sealed partial class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private FarmConfig config;
        Farm farm;
        FarmView view;
        InputActionAsset input;
        internal SaveService saves;
        SaveData data;
        VisualElement root, overlay;
        AudioClip chime;
        AudioSource sound;
        string screen, modal="", message="", chosen, questNote="";
        float nextTick, nextSave, toastEnd, sensitivity;
        int seed;
        bool crops=true, levelPending;
        FarmView.Spot held;
        Balance B => config.Rules;
        TextField title;

        void Start()
        {
            screen=SceneManager.GetActiveScene().name;
            if(screen=="Boot") { Go("MainMenu"); return; }
            root=GetComponent<UIDocument>().rootVisualElement;
            root.style.unityFont=config.Font;
            root.style.unityFontDefinition=FontDefinition.FromFont(config.Font);
            root.style.alignItems=Align.Center;
            root.style.justifyContent=Justify.Center;
            root.style.color=Tint("FFF5DA");
            root.style.fontSize=18;
            input=Instantiate(config.Controls);
            input.Enable();
            AudioListener.volume=PlayerPrefs.GetFloat("Volume",.5f);
            sensitivity=PlayerPrefs.GetFloat("Sensitivity",1);
            sound=gameObject.AddComponent<AudioSource>();
            var wave=new float[6400];
            for(int i=0;i<wave.Length;i++)
                wave[i]=.16f*Mathf.Sin(i*(i<2600?.094f:.14f))*(1-i/6400f);
            chime=AudioClip.Create("Bell",wave.Length,1,44100,false);
            chime.SetData(wave,0);
            saves??=new SaveService(Application.persistentDataPath);
            try { data=saves.Read(); }
            catch(Exception e) { Debug.LogWarning(e.Message); message="Không đọc được bản lưu"; }
            if(screen=="Farm")
            {
                if(data==null) { Go("MainMenu"); return; }
                farm=new Farm(B,new SystemClock(),data);
                farm.LevelUp+=()=>levelPending=true;
                farm.QuestDone+=q=>questNote+=$"\n✓  {q.text}   +{q.coins} xu";
                nextSave=Time.unscaledTime+30;
            }
            view=new FarmView(config,farm,screen=="CharacterSelect");
            if(farm!=null) Hud();
            else if(screen=="CharacterSelect") Select();
            else MainMenu();
        }

        void Save()
        {
            if(farm==null) return;
            saves.Write(farm);
            nextSave=Time.unscaledTime+30;
        }
        void OnApplicationPause(bool value) { if(value) Save(); }
        void OnApplicationFocus(bool value) { if(!value) Save(); }
        void OnApplicationQuit() => Save();
        void OnDestroy()
        {
            if(input) { input.Disable(); Destroy(input); }
            if(chime) Destroy(chime);
            view?.Close();
        }
        void Go(string scene)
        {
            Save();
            SceneManager.LoadScene(scene);
        }
        void Result(string text)
        {
            message=text+questNote;
            toastEnd=Time.unscaledTime+(questNote==""?2:4);
            questNote="";
            sound.PlayOneShot(chime);
            view.Refresh();
            Save();
            if(levelPending) { levelPending=false; Panel("Lên cấp!"); }
            else if(modal!="") Panel(modal);
            UpdateHud();
        }
        void Use(FarmView.Spot s,bool click=false)
        {
            if(s.name=="Đất")
            {
                var p=data.plots[s.index];
                if (data.step==0) farm.Lesson(0);
                if(data.step<5 && (data.step==1 && p.obstacle==0 || data.step==2 && p.crop>=0 ||
                    data.step==3 && (p.crop<0 || p.ready>0) || data.step==4 && p.ready==0))
                { Result("Làm theo mũi tên hoặc bỏ qua hướng dẫn"); return; }
                if(click && p.obstacle==0 && p.crop<0)
                {
                    Panel("Chọn hạt giống",s);
                    return;
                }
                view.Motor.Act(p.crop>=0 && p.ready==0);
                Result(farm.Tend(s.index,seed));
            }
            else if(s.name=="Gà")
            {
                if(data.step<5) { Result("Thu hoạch lúa mì trước"); return; }
                view.Motor.Act(false);
                Result(farm.Chicken(s.index));
            }
            else
            {
                int unlock=s.name=="Lò bánh mì" || s.name=="Khách"?B.bakeryLevel:
                    s.name=="Máy xay"?B.millLevel:s.name=="Xe tải"?B.truckLevel:1;
                if(data.level<unlock) Result("Mở ở cấp "+unlock);
                else Panel(s.name);
            }
        }
        void Update()
        {
            if(screen=="CharacterSelect" && view!=null)
            {
                foreach(var p in view.previews) p.localRotation=Quaternion.Euler(0,180+33*Mathf.Sin(Time.time),0);
            }
            if(farm==null) return;
            if(input["Pause"].WasPressedThisFrame()) Panel(modal==""?"Cài đặt":"");
            if(input["Bag"].WasPressedThisFrame()) Panel(modal==""?"Kho":"");
            view.Motor.Tick(input,sensitivity,modal!="");
            Interact();
            if(Time.unscaledTime>=nextTick)
            {
                nextTick=Time.unscaledTime+.25f;
                farm.Refresh();
                view.Refresh();
                UpdateHud();
                foreach(var pair in counters) pair.Key.text=TimeLeft(pair.Value);
            }
            if(Time.unscaledTime>=nextSave) Save();
        }
        bool mouseHeld;
        internal void Interact()
        {
            bool keyboard=input["Use"].IsPressed();
            bool down=Mouse.current!=null && Mouse.current.leftButton.isPressed;
            bool click=!mouseHeld && (down || input["ClickTarget"].WasPressedThisFrame());
            mouseHeld=down;
            if(!keyboard) held=null;
            if(modal=="")
            {
                bool overUI=PointerOnUI();
                var plot=Mouse.current!=null && !overUI && (!keyboard || click)
                    ?view.PointedPlot(Mouse.current.position.ReadValue()):null;
                view.Aim(plot);
                if(!view.Motor.Busy && Time.frameCount>ignoreUntil)
                {
                    if(click && !overUI)
                    {
                        if(plot!=null && view.Target==null)
                        {
                            message="Đến gần ô đất hơn";
                            toastEnd=Time.unscaledTime+2;
                            UpdateHud();
                        }
                        else if(view.Target!=null) Use(view.Target,true);
                    }
                    else if(keyboard && view.Target!=null && held!=view.Target)
                    {
                        held=view.Target;
                        Use(held);
                    }
                }
            }
        }
        int ignoreUntil;
        bool PointerOnUI()
        {
            if(Mouse.current==null) return false;
            var pos=Mouse.current.position.ReadValue();
            pos.y=Screen.height-pos.y;
            var hit=root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel,pos));
            return hit!=null && hit!=root && hit.pickingMode!=PickingMode.Ignore;
        }
        void LateUpdate()
        {
            if(farm!=null) Labels();
        }
    }
}
