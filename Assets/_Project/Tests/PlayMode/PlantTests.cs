using System.Collections;
using System.IO;
using System.Linq;
using GreenFields.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using MouseButton = UnityEngine.InputSystem.LowLevel.MouseButton;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace GreenFields.Tests
{
    public sealed class PlantTests
    {
        static void Press(Button button)
        {
            using var submit=NavigationSubmitEvent.GetPooled();
            submit.target=button;
            button.SendEvent(submit);
        }

        string folder;
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            if(Directory.Exists(folder)) Directory.Delete(folder,true);
        }

        [UnityTest]
        public IEnumerator MouseChoosesSeedForPointedPlot()
        {
            folder=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid().ToString());
            Directory.CreateDirectory(folder);
            var saves=new SaveService(folder);
            var rules=JsonUtility.FromJson<Balance>(File.ReadAllText(Path.Combine(Application.dataPath,"_Project/Data/Balance.json")));
            var farm=new Farm(rules,new SystemClock());
            farm.S.characterId="male";
            farm.S.step=9;
            farm.S.level=2;
            farm.S.stock[10]=2;
            farm.S.plots[0].obstacle=farm.S.plots[1].obstacle=0;
            saves.Write(farm);
            void SetStorage(Scene scene,LoadSceneMode mode)
            {
                if(scene.name=="Farm") Object.FindAnyObjectByType<GameBootstrap>().saves=saves;
            }
            SceneManager.sceneLoaded+=SetStorage;
            var mouse=InputSystem.AddDevice<Mouse>();
            try
            {
                yield return SceneManager.LoadSceneAsync("Farm");
                yield return null;
                var ui=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
                var motor=Object.FindAnyObjectByType<PlayerMotor>();
                motor.GetComponent<CharacterController>().enabled=false;
                motor.transform.position=new Vector3(-.8f,.05f,-1);
                motor.GetComponent<CharacterController>().enabled=true;
                for(int i=0;i<10;i++) yield return null;
                yield return new WaitForSeconds(.8f);
                Vector2 pos=Camera.main.WorldToScreenPoint(new Vector3(-2,.18f,0));
                var game=Object.FindAnyObjectByType<GameBootstrap>();
                void SetMouse(bool pressed)
                {
                    var state=new MouseState{position=pos};
                    InputSystem.QueueStateEvent(mouse,state.WithButton(MouseButton.Left,pressed));
                    InputSystem.Update();
                    Assert.AreEqual(pressed,mouse.leftButton.isPressed);
                    game.Interact();
                }
                SetMouse(true);
                yield return null;
                yield return null;
                Assert.NotNull(ui.Q("item-10"),"Seed picker should open on mouse down");
                Assert.AreEqual(-1,saves.Read().plots[0].crop);
                SetMouse(false);
                yield return null;
                Assert.IsFalse(ui.Q("item-11").Q<Button>().enabledSelf);
                Press(ui.Query<Button>().ToList().Single(b=>b.text=="Đóng"));
                Assert.IsNull(ui.Q("item-10"));
                Assert.AreEqual(2,saves.Read().stock[10]);
                for(int i=0;i<4;i++) yield return null;
                SetMouse(true);
                yield return null;
                SetMouse(false);
                yield return null;
                Press(ui.Q("item-10").Q<Button>());
                yield return null;
                var saved=saves.Read();
                Assert.AreEqual(1,saved.plots[0].crop);
                Assert.AreEqual(-1,saved.plots[1].crop);
                Assert.AreEqual(1,saved.stock[10]);
                Press(ui.Query<Button>().ToList().Single(b=>b.text.StartsWith("Kho ")));
                yield return null;
                Assert.IsTrue(ui.Q("item-10").Query<Label>().ToList().Any(l=>l.text=="× 1"));

            }
            finally
            {
                SceneManager.sceneLoaded-=SetStorage;
                InputSystem.RemoveDevice(mouse);

            }
        }
    }
}
