using System;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace Nova {
public static class AssistantRules {
 public const int DefaultBriefingMinute=9*60;
 public const int PhraseLimit=180;
 public static string CleanPhrase(string text){text=(text??"").Replace('\r',' ').Replace('\n',' ').Trim();return text.Length>PhraseLimit?text.Substring(0,PhraseLimit):text;}
 public static void Normalize(State s){s.NormalPhrase=CleanPhrase(s.NormalPhrase);s.SoonPhrase=CleanPhrase(s.SoonPhrase);s.OverduePhrase=CleanPhrase(s.OverduePhrase);if(s.BriefingMinute<0||s.BriefingMinute>=1440)s.BriefingMinute=DefaultBriefingMinute;s.SpeechVoice=s.SpeechVoice??"";}
 public static bool BriefingDue(State s,DateTime now){return s.SmartModule&&s.BriefingEnabled&&(!s.LastBriefing.HasValue||s.LastBriefing.Value.Date<now.Date)&&now.TimeOfDay.TotalMinutes>=s.BriefingMinute;}
 public static bool CanBrief(State s,DateTime now,bool fullscreen,bool dashboard,bool notice){return BriefingDue(s,now)&&!Rules.Suppressed(s,now)&&!fullscreen&&!dashboard&&!notice;}
 public static bool TryMinute(string text,out int minute){minute=0;DateTime t;if(!DateTime.TryParseExact((text??"").Trim(),new[]{"HH:mm","H:mm"},CultureInfo.InvariantCulture,DateTimeStyles.None,out t))return false;minute=t.Hour*60+t.Minute;return true;}
 public static string ShortTitle(string title){title=(title??"Untitled").Replace('\r',' ').Replace('\n',' ');return title.Length>62?title.Substring(0,59)+"...":title;}
 public static string Phrase(State s,int pending,int late,int soon,string title,string fallback){string text=late>0?s.OverduePhrase:soon>0?s.SoonPhrase:s.NormalPhrase;if(string.IsNullOrWhiteSpace(text))text=fallback;var tokens=new Dictionary<string,string>{{"pending",pending.ToString()},{"overdue",late.ToString()},{"soon",soon.ToString()},{"next",ShortTitle(title)}};string expanded=Regex.Replace(text,@"\{(pending|overdue|soon|next)\}",m=>tokens[m.Groups[1].Value]);return expanded.Length>240?expanded.Substring(0,237)+"...":expanded;}
 public static string Briefing(State s,DateTime now){var pending=s.Tasks.Where(t=>KnowledgeRules.ActivePending(s,t)).OrderBy(t=>t.Due??DateTime.MaxValue).ThenByDescending(Rules.Priority).ToList();int due=pending.Count(t=>t.Due.HasValue&&t.Due.Value.Date==now.Date);int late=pending.Count(t=>t.Due.HasValue&&t.Due.Value<=now);int done=s.Tasks.Count(t=>t.Done&&t.CompletedAt.HasValue&&t.CompletedAt.Value.Date==now.Date);return "Daily briefing · "+now.ToString("dd MMM",CultureInfo.InvariantCulture)+"\n"+due+" due today · "+late+" overdue\n"+pending.Count+" pending · "+done+" completed today\n"+(pending.Count==0?"All missions complete!":"Next: "+ShortTitle(pending[0].Title));}
 public static string SpeechSummary(int pending,int late,int soon){return "NOVA reminder. "+pending+" pending tasks. "+late+" overdue. "+soon+" due soon.";}
 public static string BriefingSpeech(State s,DateTime now){var p=s.Tasks.Where(t=>KnowledgeRules.ActivePending(s,t)).ToList();return "NOVA daily briefing. "+p.Count(t=>t.Due.HasValue&&t.Due.Value.Date==now.Date)+" due today. "+p.Count(t=>t.Due.HasValue&&t.Due.Value<=now)+" overdue. "+p.Count+" pending tasks.";}
}
}
