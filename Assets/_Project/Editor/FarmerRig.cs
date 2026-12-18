using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace GreenFields.Editor
{
    internal static class FarmerRig
    {
        const string Path="Assets/_Project/Art/";
        internal static void Bind(GameObject root)
        {
            var bones=new List<HumanBone>();
            Transform Bone(Transform parent,string name,float x,float y,float z=0)
            {
                var t=new GameObject(name).transform;
                t.SetParent(parent,false);
                t.localPosition=new Vector3(x,y,z);
                bones.Add(new HumanBone{boneName=name,humanName=name,limit=new HumanLimit{useDefaultValues=true}});
                return t;
            }
            var hips=Bone(root.transform,"Hips",0,.68f);
            var spine=Bone(hips,"Spine",0,.18f);
            var chest=Bone(spine,"Chest",0,.16f);
            var neck=Bone(chest,"Neck",0,.17f);
            Bone(neck,"Head",0,.24f);
            foreach(int s in new[]{-1,1})
            {
                string prefix=s<0?"Left":"Right";
                var thigh=Bone(hips,prefix+"UpperLeg",s*.155f,-.02f);
                var shin=Bone(thigh,prefix+"LowerLeg",0,-.26f,.018f);
                var foot=Bone(shin,prefix+"Foot",0,-.27f,-.018f);
                Bone(foot,prefix+"Toes",0,-.075f,.18f);
                var upper=Bone(chest,prefix+"UpperArm",s*.34f,.06f);
                var lower=Bone(upper,prefix+"LowerArm",s*.21f,0);
                Bone(lower,prefix+"Hand",s*.20f,0);
            }
            var animator=root.AddComponent<Animator>();
            var avatar=AssetDatabase.LoadAssetAtPath<Avatar>(Path+"Farmer.asset");
            if(!avatar)
            {
                var description=new HumanDescription {
                    human=bones.ToArray(),
                    skeleton=root.GetComponentsInChildren<Transform>().Select(t=>new SkeletonBone {
                        name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale
                    }).ToArray(),
                    upperArmTwist=.5f,lowerArmTwist=.5f,upperLegTwist=.5f,lowerLegTwist=.5f,
                    armStretch=.05f,legStretch=.05f,hasTranslationDoF=false
                };
                avatar=AvatarBuilder.BuildHumanAvatar(root,description);
                if(!avatar.isValid || !avatar.isHuman) throw new System.Exception("Invalid farmer avatar");
                avatar.name="Farmer";
                AssetDatabase.CreateAsset(avatar,Path+"Farmer.asset");
            }
            animator.avatar=avatar;
            const string file=Path+"Farmer.controller";
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(file);
            if(!controller)
            {
                controller=AnimatorController.CreateAnimatorControllerAtPath(file);
                var machine=controller.layers[0].stateMachine;
                foreach(var name in new[]{"Idle","Walk","Run","Interact","Water"})
                {
                    var state=machine.AddState(name);
                    var clip=new AnimationClip{name=name};
                    var bob=name=="Run"?.07f:name=="Walk"?.05f:.013f;
                    var curve=AnimationCurve.EaseInOut(0,.68f,.5f,.68f+bob);
                    curve.AddKey(1,.68f);
                    clip.SetCurve("Hips",typeof(Transform),"localPosition.y",curve);
                    var settings=AnimationUtility.GetAnimationClipSettings(clip);
                    settings.loopTime=true;
                    AnimationUtility.SetAnimationClipSettings(clip,settings);
                    AssetDatabase.AddObjectToAsset(clip,controller);
                    state.motion=clip;
                }
                EditorUtility.SetDirty(controller);
            }
            animator.runtimeAnimatorController=controller;
            animator.applyRootMotion=false;
        }
    }
}
