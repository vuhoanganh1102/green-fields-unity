using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine;

namespace GreenFields.Tests
{
    public sealed class BootTests
    {
        [UnityTest] public IEnumerator BootLoadsVietnameseMenu()
        {
            yield return SceneManager.LoadSceneAsync("Boot");
            for(int i=0;i<50 && SceneManager.GetActiveScene().name!="MainMenu";i++) yield return null;
            yield return null;
            Assert.AreEqual("MainMenu",SceneManager.GetActiveScene().name);
            var ui=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            Assert.IsTrue(ui.Query<Button>().ToList().Exists(x=>x.text=="Game mới"));
        }
    }
}
