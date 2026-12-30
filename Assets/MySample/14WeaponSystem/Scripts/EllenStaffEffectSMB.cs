using UnityEngine;

namespace MySample.WeaponSystem
{
    public class EllenStaffEffectSMB : StateMachineBehaviour
    {
        public int effectIndex;

        // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            PlayerController ctrl = animator.GetComponent<PlayerController>();
            if (ctrl != null)
            {
                ctrl.meleeWeapon.effect[effectIndex].Activate();
            }

            /*EllenTrailEffect ellenTrailEffect = animator.GetComponent<EllenTrailEffect>();
            if (ellenTrailEffect != null)
            {
                ellenTrailEffect.effects[effectIndex].Activate();
            }*/

        }
    }
}