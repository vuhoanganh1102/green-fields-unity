using UnityEngine;
using UnityEngine.InputSystem;
namespace GreenFields.Core
{
    public sealed class FarmConfig : ScriptableObject
    {
        [SerializeField] private Balance balance;
        [SerializeField] private InputActionAsset controls;
        [SerializeField] private Font font;
        [SerializeField] private Shader shader;
        [SerializeField] private GameObject[] farmers;
        public Balance Rules => balance;
        public InputActionAsset Controls => controls;
        public Font Font => font;
        public Shader Shader => shader;
        public GameObject[] Farmers => farmers;
#if UNITY_EDITOR
        public void SetRules(Balance rules) => balance = rules;
        public void Configure(Balance rules, InputActionAsset actions, Font typeface, Shader lit, GameObject[] players)
        {
            balance = rules;
            controls = actions;
            font = typeface;
            shader = lit;
            farmers = players;
        }
#endif
    }
}
