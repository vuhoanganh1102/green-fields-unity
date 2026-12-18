using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GreenFields
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        CinemachineThirdPersonFollow follow;
        Transform pivot;
        CharacterController driver;
        Farmer farmer;
        float yaw, pitch=32, until;
        bool water;
        internal bool Busy => Time.time < until;
        internal void Init(Camera camera,Farmer avatar)
        {
            driver=GetComponent<CharacterController>();
            driver.center=Vector3.up;
            driver.radius=.36f;
            farmer=avatar;
            camera.gameObject.AddComponent<CinemachineBrain>();
            pivot=Art.Group(transform.parent,"Focus");
            var rig=Art.Group(transform.parent,"Orbit").gameObject;
            var cm=rig.AddComponent<CinemachineCamera>();
            cm.Follow=pivot;
            cm.Lens.FieldOfView=48;
            follow=rig.AddComponent<CinemachineThirdPersonFollow>();
            follow.ShoulderOffset=new Vector3(.5f,0,0);
            follow.VerticalArmLength=0;
            follow.CameraDistance=6.3f;
            follow.Damping=new Vector3(.13f,.12f,.15f);
            follow.AvoidObstacles.Enabled=true;
            follow.AvoidObstacles.CollisionFilter=1<<8;
            follow.AvoidObstacles.CameraRadius=.24f;
            follow.AvoidObstacles.IgnoreTag="Player";
            Track();
        }
        internal void Act(bool watering)
        {
            until=Time.time+.48f;
            water=watering;
        }
        void Track()
        {
            pivot.SetPositionAndRotation(transform.position+Vector3.up*1.38f,Quaternion.Euler(pitch,yaw,0));
        }
        internal void Tick(InputActionAsset input,float sensitivity,bool paused)
        {
            var move=Vector2.zero;
            if (!paused)
            {
                if(input["Orbit"].IsPressed())
                {
                    var delta=input["Look"].ReadValue<Vector2>()*sensitivity*.15f;
                    yaw+=delta.x;
                    pitch=Mathf.Clamp(pitch-delta.y,-10,60);
                }
                follow.CameraDistance=Mathf.Clamp(follow.CameraDistance-Mathf.Sign(input["Zoom"].ReadValue<float>())*
                    (input["Zoom"].ReadValue<float>()==0?0:.45f),4,10);
                if (!Busy) move=input["Move"].ReadValue<Vector2>();
            }
            var velocity=Quaternion.Euler(0,yaw,0)*new Vector3(move.x,0,move.y)*(input["Run"].IsPressed()?6:3.5f);
            if(velocity.sqrMagnitude>.01f)
                transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(velocity),Time.deltaTime*10);
            driver.Move((velocity+Vector3.down*5)*Time.deltaTime);
            farmer.Pose(velocity.magnitude,Busy?Mathf.Sin((until-Time.time)*Mathf.PI/.48f):0,water);
            Track();
        }
    }
}
