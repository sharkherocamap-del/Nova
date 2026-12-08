using System;
using System.Linq;
using System.Speech.Synthesis;

namespace Nova {
// Installed Windows SAPI voices only. Lazy construction; no network or bundled voice files.
internal sealed class LocalSpeech : IDisposable {
 SpeechSynthesizer engine;
 public string[] Voices(out string error){error=null;try{using(var probe=new SpeechSynthesizer())return probe.GetInstalledVoices().Where(v=>v.Enabled).Select(v=>v.VoiceInfo.Name).Distinct().ToArray();}catch(Exception e){error=e.Message;return new string[0];}}
 public bool Speak(string text,string voice,out string error){error=null;try{Stop();if(engine==null){engine=new SpeechSynthesizer();engine.SetOutputToDefaultAudioDevice();}if(!string.IsNullOrEmpty(voice))engine.SelectVoice(voice);else {var voices=engine.GetInstalledVoices().Where(v=>v.Enabled).ToList();if(voices.Count==0)throw new InvalidOperationException("No enabled Windows speech voice is installed.");var preferred=voices.FirstOrDefault(v=>v.VoiceInfo.Culture.TwoLetterISOLanguageName=="en")??voices[0];engine.SelectVoice(preferred.VoiceInfo.Name);}engine.SpeakAsync(text??"");return true;}catch(Exception e){error=e.Message;Dispose();return false;}}
 public void Stop(){if(engine!=null)try{engine.SpeakAsyncCancelAll();}catch{}}
 public void Dispose(){if(engine!=null){Stop();try{engine.Dispose();}catch{}engine=null;}}
}
}
