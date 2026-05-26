using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatAudioFeedback : MonoBehaviour
    {
        [SerializeField] private AudioSource catAudioSource;
        [SerializeField] private AudioSource sfxAudioSource;
        [SerializeField] private AudioClip softMeow;
        [SerializeField] private AudioClip purrLoop;
        [SerializeField] private AudioClip surprisedMew;
        [SerializeField] private AudioClip annoyedMew;
        [SerializeField] private AudioClip playfulAttack;
        [SerializeField] private AudioClip reactionUnlock;
        [SerializeField] private AudioClip handBounce;

        private bool purrPlaying;

        private void Awake()
        {
            if (catAudioSource == null)
            {
                catAudioSource = gameObject.AddComponent<AudioSource>();
                catAudioSource.playOnAwake = false;
                catAudioSource.loop = false;
            }

            if (sfxAudioSource == null)
            {
                sfxAudioSource = gameObject.AddComponent<AudioSource>();
                sfxAudioSource.playOnAwake = false;
                sfxAudioSource.loop = false;
            }
        }

        public void PlayReaction(CatReactionState state)
        {
            switch (state)
            {
                case CatReactionState.ChinSuccess:
                case CatReactionState.HeadSuccess:
                case CatReactionState.BackSuccess:
                case CatReactionState.FrontPawTouch:
                    PlayOneShot(catAudioSource, softMeow);
                    break;
                case CatReactionState.Purr:
                    StartPurr();
                    break;
                case CatReactionState.BellySuccess:
                case CatReactionState.BackPawTwitch:
                    PlayOneShot(catAudioSource, surprisedMew);
                    break;
                case CatReactionState.EarWarning:
                case CatReactionState.TailWarning:
                case CatReactionState.BellyWarning:
                    StopPurr();
                    PlayOneShot(catAudioSource, annoyedMew);
                    break;
                case CatReactionState.BellyCounter:
                    StopPurr();
                    PlayOneShot(catAudioSource, playfulAttack);
                    PlayOneShot(sfxAudioSource, handBounce);
                    break;
                default:
                    StopPurr();
                    break;
            }
        }

        public void PlayUnlock()
        {
            PlayOneShot(sfxAudioSource, reactionUnlock);
        }

        private void StartPurr()
        {
            if (purrPlaying || purrLoop == null || catAudioSource == null)
            {
                return;
            }

            catAudioSource.clip = purrLoop;
            catAudioSource.loop = true;
            catAudioSource.Play();
            purrPlaying = true;
        }

        private void StopPurr()
        {
            if (!purrPlaying || catAudioSource == null)
            {
                return;
            }

            catAudioSource.Stop();
            catAudioSource.loop = false;
            catAudioSource.clip = null;
            purrPlaying = false;
        }

        private static void PlayOneShot(AudioSource source, AudioClip clip)
        {
            if (source == null || clip == null)
            {
                return;
            }

            source.PlayOneShot(clip);
        }
    }
}
