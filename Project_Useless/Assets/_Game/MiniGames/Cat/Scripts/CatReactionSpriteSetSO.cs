using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [CreateAssetMenu(menuName = "Useless Masters/Cat/Reaction Sprite Set")]
    public sealed class CatReactionSpriteSetSO : ScriptableObject
    {
        public Sprite idle;
        public Sprite chinSuccess;
        public Sprite headSuccess;
        public Sprite backSuccess;
        public Sprite purr;
        public Sprite earWarning;
        public Sprite bellySuccess;
        public Sprite bellyWarning;
        public Sprite bellyCounter;
        public Sprite tailWarning;
        public Sprite frontPawTouch;
        public Sprite backPawTwitch;
        public Sprite[] idleFrames;
        public Sprite[] chinSuccessFrames;
        public Sprite[] headSuccessFrames;
        public Sprite[] backSuccessFrames;
        public Sprite[] purrFrames;
        public Sprite[] earWarningFrames;
        public Sprite[] bellySuccessFrames;
        public Sprite[] bellyWarningFrames;
        public Sprite[] bellyCounterFrames;
        public Sprite[] tailWarningFrames;
        public Sprite[] frontPawTouchFrames;
        public Sprite[] backPawTwitchFrames;

        public Sprite Get(CatReactionState state)
        {
            return state switch
            {
                CatReactionState.ChinSuccess => chinSuccess != null ? chinSuccess : idle,
                CatReactionState.HeadSuccess => headSuccess != null ? headSuccess : idle,
                CatReactionState.BackSuccess => backSuccess != null ? backSuccess : idle,
                CatReactionState.Purr => purr != null ? purr : idle,
                CatReactionState.EarWarning => earWarning != null ? earWarning : idle,
                CatReactionState.BellySuccess => bellySuccess != null ? bellySuccess : idle,
                CatReactionState.BellyWarning => bellyWarning != null ? bellyWarning : (bellySuccess != null ? bellySuccess : idle),
                CatReactionState.BellyCounter => bellyCounter != null ? bellyCounter : idle,
                CatReactionState.TailWarning => tailWarning != null ? tailWarning : idle,
                CatReactionState.FrontPawTouch => frontPawTouch != null ? frontPawTouch : (headSuccess != null ? headSuccess : idle),
                CatReactionState.BackPawTwitch => backPawTwitch != null ? backPawTwitch : (bellySuccess != null ? bellySuccess : idle),
                _ => idle
            };
        }

        public Sprite[] GetFrames(CatReactionState state)
        {
            return state switch
            {
                CatReactionState.ChinSuccess => HasFrames(chinSuccessFrames) ? chinSuccessFrames : null,
                CatReactionState.HeadSuccess => HasFrames(headSuccessFrames) ? headSuccessFrames : null,
                CatReactionState.BackSuccess => HasFrames(backSuccessFrames) ? backSuccessFrames : null,
                CatReactionState.Purr => HasFrames(purrFrames) ? purrFrames : null,
                CatReactionState.EarWarning => HasFrames(earWarningFrames) ? earWarningFrames : null,
                CatReactionState.BellySuccess => HasFrames(bellySuccessFrames) ? bellySuccessFrames : null,
                CatReactionState.BellyWarning => HasFrames(bellyWarningFrames) ? bellyWarningFrames : null,
                CatReactionState.BellyCounter => HasFrames(bellyCounterFrames) ? bellyCounterFrames : null,
                CatReactionState.TailWarning => HasFrames(tailWarningFrames) ? tailWarningFrames : null,
                CatReactionState.FrontPawTouch => HasFrames(frontPawTouchFrames) ? frontPawTouchFrames : null,
                CatReactionState.BackPawTwitch => HasFrames(backPawTwitchFrames) ? backPawTwitchFrames : null,
                _ => HasFrames(idleFrames) ? idleFrames : null
            };
        }

        private static bool HasFrames(Sprite[] frames)
        {
            return frames != null && frames.Length > 0 && frames[0] != null;
        }
    }
}
