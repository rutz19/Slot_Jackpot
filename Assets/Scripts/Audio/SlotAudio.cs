using UnityEngine;

namespace Jackpot.Audio
{
    public sealed class SlotAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip spin, stop, win, jackpot, click;
        public bool Muted { get; private set; }
        public void Configure(AudioSource audioSource, AudioClip spinClip, AudioClip stopClip,
            AudioClip winClip, AudioClip jackpotClip, AudioClip clickClip)
        { source=audioSource; spin=spinClip; stop=stopClip; win=winClip; jackpot=jackpotClip; click=clickClip; }
        public void ToggleMute() { Muted = !Muted; source.mute = Muted; }
        public void Spin() => Play(spin);
        public void StopReel() => Play(stop);
        public void Win(bool isJackpot) => Play(isJackpot ? jackpot : win);
        public void Click() => Play(click);
        private void Play(AudioClip clip) { if (clip && source) source.PlayOneShot(clip); }
    }
}
