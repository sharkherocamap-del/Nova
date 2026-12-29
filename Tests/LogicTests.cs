using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Runtime.Serialization.Json;
using Nova;
class LogicTests {
 static int tests;
 static void Check(bool ok,string name){if(!ok)throw new Exception("FAIL: "+name);tests++;Console.WriteLine("PASS: "+name);}
 static void Main(){
 tests+=DocumentDropTests.Run();
 tests+=FeedingTests.Run();
 tests+=HousingTests.Run();
 tests+=DialogueTests.Run();
 tests+=KnowledgeTests.Run();
 tests+=BehaviorTests.Run();
 tests+=AppearanceTests.Run();
 tests+=WizardTests.Run();
 Check(UpdateRules.StableVersion("v3.0.10")>UpdateRules.StableVersion("v3.0.2"),"numeric update version");
 Check(UpdateRules.StableVersion("v3.0.2-rc1")==null,"prerelease rejected");
 Check(UpdateRules.StableVersion("v03.0.2")==null,"noncanonical tag rejected");
 Check(!UpdateRules.Repository("YOUR-USERNAME/NOVA"),"placeholder repository disabled");
 Check(!UpdateRules.Repository("owner/repo/other"),"repository path rejected");
 Check(UpdateRules.AssetUrl("owner/NOVA","v3.0.2","https://github.com/owner/NOVA/releases/download/v3.0.2/NOVA.exe"),"exact asset URL");
 Check(!UpdateRules.AssetUrl("owner/NOVA","v3.0.2","https://evil.example/NOVA.exe"),"foreign asset URL rejected");
 Check(UpdateRules.Digest("sha256:"+new string('a',64))&&!UpdateRules.Digest("sha256:bad"),"digest shape");
var now=new DateTime(2026,12,4,12,0,0);var s=new State{Next=now.AddMinutes(30)};var t=new Mission{Title="Test",Due=now.AddHours(26)};s.Tasks.Add(t);
 Check(Rules.NextAlert(s,now)==now.AddMinutes(30),"regular interval outside smart window");
 t.Due=now.AddMinutes(90);t.LastAlert=now;Check(Rules.NextAlert(s,now)==now.AddMinutes(15),"3h cadence");
 t.Due=now.AddMinutes(65);Check(Rules.NextAlert(s,now)==now.AddMinutes(5),"upcoming urgency boundary");
 Check(Rules.NextAlert(s,now.AddMinutes(5))==now.AddMinutes(5),"boundary remains due after crossing");
 t.Due=now.AddMinutes(10);t.LastAlert=now;Check(Rules.NextAlert(s,now)==now.AddMinutes(5),"15m cadence");
 t.Due=now;t.LastAlert=now.AddMinutes(-1);Check(Rules.NextAlert(s,now)==now,"deadline crossing");
 Rules.Acknowledge(s,now);Check(Rules.NextAlert(s,now)==now.AddMinutes(15),"overdue cadence");
 s.Interval=2;Rules.ResetSchedule(s,now);Check(Rules.NextAlert(s,now)==now.AddMinutes(2),"smart never lengthens regular interval");
 s.FocusUntil=now.AddMinutes(25);s.SnoozeUntil=now.AddMinutes(30);Check(Rules.Suppressed(s,now)&&Rules.NextAlert(s,now)==now.AddMinutes(30),"focus and snooze override both schedules");
 s.Enabled=false;Check(Rules.NextAlert(s,now)==DateTime.MaxValue&&Rules.Suppressed(s,now),"paused blocks scheduling");
 s.Enabled=true;s.FocusUntil=null;s.SnoozeUntil=null;s.Smart=false;Check(Rules.NextAlert(s,now)==s.Next,"smart disabled");t.Done=true;Check(Rules.NextAlert(s,now)==DateTime.MaxValue,"no pending tasks");
 var daily=new Mission{Due=now.AddDays(-4),Repeat="Daily",RepeatEvery=1};daily.Subtasks.Add(new Subtask{Title="Check",Done=true});s.Tasks.Add(daily);var next=Rules.Complete(s,daily,now);Check(next.Due==now.AddDays(1)&&daily.Done,"daily skips missed occurrences");Check(!next.Subtasks[0].Done&&daily.Subtasks[0].Done,"subtask reset and history");Check(Rules.Complete(s,daily,now)==null,"double completion does not duplicate");daily.Done=false;s.Tasks.Remove(next);Check(Rules.Complete(s,daily,now)==null,"deleted successor does not recreate duplicate history");
 var month=new Mission{Due=new DateTime(2028,1,31,9,30,0),Repeat="Monthly",AnchorDay=31};var feb=Rules.NextDue(month,month.Due.Value);Check(feb==new DateTime(2028,2,29,9,30,0),"leap year monthly clamp");month.Due=feb;Check(Rules.NextDue(month,feb.Value)==new DateTime(2028,3,31,9,30,0),"monthly original anchor restored");
 var weekly=new Mission{Due=now,Repeat="Weekly",RepeatEvery=2};Check(Rules.NextDue(weekly,now)==now.AddDays(14),"custom weekly interval");
 var ser=new DataContractJsonSerializer(typeof(State));using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[{\"Title\":\"Old task\",\"Done\":false}],\"Interval\":45,\"Duration\":0,\"Enabled\":false}"))){var migrated=(State)ser.ReadObject(f);migrated.Normalize(now);Check(migrated.Smart&&migrated.Soon15==5&&migrated.Interval==45&&migrated.Duration==0&&!migrated.Enabled&&migrated.Tasks[0].Category=="General"&&migrated.Tasks[0].Subtasks.Count==0,"V1.0 JSON migration");}
 using(var f=new MemoryStream()){ser.WriteObject(f,s);f.Position=0;var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(restored.Tasks.Count==s.Tasks.Count&&restored.Tasks.Any(x=>x.Title==daily.Title&&x.Done&&x.Subtasks.Count==1),"JSON roundtrip");}
 // V1.2 personality defaults, compatibility and precedence.
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[],\"Smart\":false,\"Interval\":17,\"Hidden\":true}"))){var migrated=(State)ser.ReadObject(f);migrated.Normalize(now);Check(migrated.Skin=="Pearl"&&migrated.PersonalityMode=="Calm"&&migrated.RobotSize==100&&migrated.AnimateRobot&&migrated.HoverReaction&&!migrated.RobotSound&&migrated.Smart&&migrated.Interval==17&&migrated.Hidden,"V1.1 appearance migration");}
 var appearance=new State{Skin="Violet",PersonalityMode="Playful",RobotSize=140,AnimateRobot=false,HoverReaction=false,RobotSound=true};using(var f=new MemoryStream()){ser.WriteObject(f,appearance);f.Position=0;var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(restored.Skin=="Violet"&&restored.PersonalityMode=="Playful"&&restored.RobotSize==140&&!restored.AnimateRobot&&!restored.HoverReaction&&restored.RobotSound,"appearance settings roundtrip");}
 appearance.Skin="bad";appearance.PersonalityMode=null;appearance.RobotSize=999;appearance.Normalize(now);Check(appearance.Skin=="Pearl"&&appearance.PersonalityMode=="Calm"&&appearance.RobotSize==160,"invalid appearance normalized");appearance.RobotSize=-1;appearance.Normalize(now);Check(appearance.RobotSize==60,"minimum robot size");
 Check(Personality.Resolve(true,"Overdue",true,true,true,true,"Happy")=="Sleepy","suppression overrides alert and celebration");
 Check(Personality.Resolve(false,"Overdue",true,true,true,true,"Happy")=="Overdue","alert overrides celebration and hover");
 Check(Personality.Resolve(false,"",true,true,true,true,"Happy")=="Celebrate","celebration overrides hover");
 Check(Personality.Resolve(false,"",false,true,true,true,"Happy")=="Curious","hover overrides idle");
 Check(Personality.Resolve(false,"",false,true,false,true,"Happy")=="Happy","hover disabled");
 Check(Personality.Resolve(false,"",false,false,true,false,"Happy")=="Idle","static idle mode");
 Check(Personality.Resolve(false,"Reminder",false,false,false,false,"Idle")=="Reminder","static mode still displays alerts");
 Check(Enumerable.Range(0,100).All(i=>Personality.IdleMood("Minimal",i)=="Idle"),"minimal does not change idle mood");
 Check(Enumerable.Range(0,100).All(i=>Personality.Expressions.Contains(Personality.IdleMood("Calm",i))&&Personality.Expressions.Contains(Personality.IdleMood("Playful",i))),"all generated moods supported");
 Check(Enumerable.Range(0,100).Select(i=>Personality.IdleMood("Playful",i)).Distinct().Count()>Enumerable.Range(0,100).Select(i=>Personality.IdleMood("Calm",i)).Distinct().Count(),"playful has more variety");
 var random=new Random(42);Check(Enumerable.Range(0,100).All(i=>{int a=Personality.IdleDelay("Calm",random),b=Personality.IdleDelay("Playful",random),d=Personality.IdleDelay("Minimal",random);return a>=7&&a<=14&&b>=3&&b<=7&&d>=20&&d<=30;}),"idle timing bounds");
 Check(Personality.Greeting("Minimal",99)=="Task reminder"&&Personality.Greeting("Playful",1)!=Personality.Greeting("Calm",1),"personality messages");
 // V1.3: factual timestamps, period statistics, CSV and backups.
 var prod=new State();var on=new Mission{Title="On time",CreatedAt=now.AddDays(-1),Due=now};var late=new Mission{Title="Late",CreatedAt=now,Due=now.AddMinutes(-1)};var noDue=new Mission{Title="No due",CreatedAt=now};var legacy=new Mission{Title="Legacy",Done=true};var pend=new Mission{Title="Pending",Due=now.AddMinutes(-1)};prod.Tasks.AddRange(new[]{on,late,noDue,legacy,pend});
 Rules.Complete(prod,on,now);Rules.Complete(prod,late,now);Rules.Complete(prod,noDue,now);
 Check(on.CompletedAt==now&&on.DueAtCompletion==now,"completion records exact time and deadline");on.Due=now.AddDays(-3);Check(Productivity.Outcome(on)=="On time","editing due date preserves original outcome");
 Check(Productivity.Outcome(late)=="Late"&&Productivity.Outcome(noDue)=="No deadline"&&Productivity.Outcome(legacy)=="Unknown","outcome classification");
 var stats=Productivity.Period(prod.Tasks,now.Date,now.Date);Check(stats.Completed==3&&stats.Created==2&&stats.OnTime==1&&stats.Late==1&&stats.NoDeadline==1&&stats.UnknownCompletion==1,"period stats exclude legacy completion");
 Check(Productivity.History(prod.Tasks,now.Date,now.Date,false).Count()==3&&Productivity.History(prod.Tasks,null,now.Date,true).Count()==4,"dated and all history");
 Check(Productivity.InRange(now.Date.AddHours(23),now.Date,now.Date)&&!Productivity.InRange(now.Date.AddDays(1),now.Date,now.Date),"inclusive local date boundaries");
 var summary=Productivity.Summary(prod.Tasks,now,now);Check(summary.Due==2&&summary.PendingDue==1&&summary.Completed==3&&summary.Overdue==1,"daily counts and current overdue");
 Rules.Reopen(on);Check(!on.Done&&!on.CompletedAt.HasValue&&!on.DueAtCompletion.HasValue&&Productivity.Outcome(on)=="Pending","reopen clears history timestamp");
 var rec=new Mission{Title="Recurring",Repeat="Weekly",Due=now,CreatedAt=now.AddDays(-7)};prod.Tasks.Add(rec);var successor=Rules.Complete(prod,rec,now);Check(rec.CompletedAt==now&&successor.CreatedAt==now&&!successor.CompletedAt.HasValue&&!successor.DueAtCompletion.HasValue,"recurrence independent timestamps");
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[{\"Title\":\"Old completed\",\"Done\":true}]}"))){var migrated=(State)ser.ReadObject(f);migrated.Normalize(now);Check(migrated.Tasks[0].Done&&!migrated.Tasks[0].CompletedAt.HasValue&&!migrated.Tasks[0].CreatedAt.HasValue,"legacy timestamps not invented");}
 Check(Productivity.CsvCell("=1+1")=="\"'=1+1\""&&Productivity.CsvCell("a,\"b\"")=="\"a,\"\"b\"\"\"","CSV quoting and formula protection");
 using(var sw=new StringWriter()){Productivity.WriteCsv(sw,prod.Tasks);Check(sw.ToString().Contains("Deadline at completion local")&&sw.ToString().Contains("\"Recurring\""),"CSV includes history and recurrence");}
 string temp=Path.Combine(Path.GetTempPath(),"nova-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);try{string json=Path.Combine(temp,"backup.json"),csv=Path.Combine(temp,"export.csv");BackupData.Write(json,prod);var restored=BackupData.Read(json,now);Check(restored.Tasks.Count==prod.Tasks.Count&&restored.Tasks.Single(task=>task.Title=="Late").CompletedAt==now,"validated backup roundtrip");BackupData.Write(json,prod);Check(BackupData.Read(json,now).Tasks.Count==prod.Tasks.Count,"atomic replacement of backup");BackupData.ExportCsv(csv,prod.Tasks);var data=File.ReadAllBytes(csv);Check(data.Length>3&&data[0]==0xef&&data[1]==0xbb&&data[2]==0xbf,"UTF-8 BOM export");
 bool rejected=false;File.WriteAllText(json,"{}");try{BackupData.Read(json,now);}catch(InvalidDataException){rejected=true;}Check(rejected,"unrelated JSON rejected");
 rejected=false;var duplicate=new State();duplicate.Tasks.Add(new Mission{Id="same"});duplicate.Tasks.Add(new Mission{Id="same"});BackupData.Write(json,duplicate);try{BackupData.Read(json,now);}catch(InvalidDataException){rejected=true;}Check(rejected,"duplicate IDs rejected");
 rejected=false;File.WriteAllText(json,"{\"Tasks\":[null]}");try{BackupData.Read(json,now);}catch(InvalidDataException){rejected=true;}Check(rejected,"null task entry rejected");
 }finally{Directory.Delete(temp,true);}
 // V1.4 pure parser tests: fixed Friday 4 December 2026, 12:00 local.
 var q=QuickEntry.Parse("Remind me to check DUT tomorrow at 3 PM, high priority #Work",now);Check(q.Valid&&q.Draft.Title=="check DUT"&&q.Draft.Due==now.Date.AddDays(1).AddHours(15)&&q.Draft.Priority=="High"&&q.Draft.Category=="Work","quick entry combined natural language");
 q=QuickEntry.Parse("Inspect fixture every Monday at 09:00",now);Check(q.Valid&&q.Draft.Repeat=="Weekly"&&q.Draft.Due==new DateTime(2026,12,7,9,0,0),"weekday recurrence");
 q=QuickEntry.Parse("Review in 45 minutes",now);Check(q.Valid&&q.Draft.Due==now.AddMinutes(45),"relative minutes");
 q=QuickEntry.Parse("Review in 1 minute",now.AddSeconds(30));Check(q.Valid&&q.Draft.Due==now.AddMinutes(2),"relative deadlines round up to minute");
 q=QuickEntry.Parse("Review on 2026-12-20 at 16:30",now);Check(q.Valid&&q.Draft.Due==new DateTime(2026,12,20,16,30,0),"ISO date");
 q=QuickEntry.Parse("Review by 05/12/2026 15:30",now);Check(q.Valid&&q.Draft.Due==new DateTime(2026,12,5,15,30,0),"day first date with clock");
 q=QuickEntry.Parse("Read notes",now);Check(q.Valid&&!q.Draft.Due.HasValue&&q.Draft.Title=="Read notes","plain task no deadline");
 q=QuickEntry.Parse("Read notes tomorrow",now);Check(q.Valid&&q.Draft.Due==now.Date.AddDays(1).AddHours(17)&&q.Warnings.Count>0,"date only default time disclosed");
 q=QuickEntry.Parse("Call supplier at 9 AM",now);Check(q.Valid&&q.Draft.Due==now.Date.AddDays(1).AddHours(9),"time only rolls forward");
 q=QuickEntry.Parse("Call supplier at 12 AM",now);Check(q.Valid&&q.Draft.Due==now.Date.AddDays(1),"midnight conversion");
 q=QuickEntry.Parse("Call supplier at 12 PM",now.AddHours(-1));Check(q.Valid&&q.Draft.Due==now,"noon conversion");
 q=QuickEntry.Parse("Review next Monday",now);Check(q.Valid&&q.Draft.Due==new DateTime(2026,12,7,17,0,0),"next calendar week");
 q=QuickEntry.Parse("Review Friday",now);Check(q.Valid&&q.Draft.Due==new DateTime(2026,12,11,17,0,0),"bare weekday strictly after today");
 q=QuickEntry.Parse("Backup every 2 weeks tomorrow at 18:30",now);Check(q.Valid&&q.Draft.Repeat=="Weekly"&&q.Draft.RepeatEvery==2&&q.Draft.Due==now.Date.AddDays(1).AddHours(18.5),"repeat interval with explicit start");
 q=QuickEntry.Parse("Check meter monthly",now);Check(q.Valid&&q.Draft.Repeat=="Monthly"&&q.Draft.Due==now.Date.AddHours(17),"recurrence only default");
 q=QuickEntry.Parse("Kiểm tra thiết bị tomorrow category: \"Test Lab\" urgent priority",now);Check(q.Valid&&q.Draft.Title=="Kiểm tra thiết bị"&&q.Draft.Category=="Test Lab"&&q.Draft.Priority=="Urgent","Unicode title and quoted category");
 Check(!QuickEntry.Parse("Review 2026-02-30",now).Valid,"invalid date rejected");
 Check(!QuickEntry.Parse("Review at 25:00",now).Valid&&!QuickEntry.Parse("Review at 13 PM",now).Valid&&!QuickEntry.Parse("Review at 10:99",now).Valid,"invalid clock rejected");
 Check(!QuickEntry.Parse("Review today tomorrow",now).Valid&&!QuickEntry.Parse("Review in 3 hours tomorrow",now).Valid,"duplicate or conflicting date rejected");
 Check(!QuickEntry.Parse("Review every 0 days",now).Valid&&!QuickEntry.Parse("Review every 366 months",now).Valid,"repeat interval validation");
 Check(!QuickEntry.Parse("Review tomorrow every Monday",now).Valid,"weekday recurrence conflict");
 Check(!QuickEntry.Parse("Review high priority urgent priority",now).Valid,"conflicting priorities");
 Check(!QuickEntry.Parse("Review #Work #Personal",now).Valid,"conflicting categories");
 Check(!QuickEntry.Parse("tomorrow at 3 PM",now).Valid&&!QuickEntry.Parse("",now).Valid,"empty title rejected");
 q=QuickEntry.Parse("Review at 3",now);Check(q.Valid&&q.Warnings.Count>0&&q.Draft.Due.Value.Hour==3,"bare hour warning");
 q=QuickEntry.Parse("Review today at 08:00",now);Check(q.Valid&&q.Draft.Due<now&&q.Warnings.Any(x=>x.Contains("already past")),"past date warning");
 q=QuickEntry.Parse("Review every year",now);Check(q.Valid&&q.Draft.Title=="Review every year"&&q.Draft.Repeat=="None"&&q.Warnings.Count>0,"unsupported recurrence preserved and warned");
 Check(!QuickEntry.Parse(new string('x',1001),now).Valid&&!QuickEntry.Parse("Two\nlines",now).Valid,"input bounds");
 var quickState=new State();q=QuickEntry.Parse("Check meter every 2 months on 2027-01-31 at 9 AM",now);quickState.Tasks.Add(q.Draft);var following=Rules.Complete(quickState,q.Draft,q.Draft.Due.Value);Check(following.Due==new DateTime(2027,3,31,9,0,0),"parsed recurrence integrates with existing rules");
 // V1.5: desktop positioning, edge snapping, fullscreen geometry, settings migration.
 Check(DesktopRules.Position(-1920,1920,104,0)==-1920,"left monitor negative origin");
 Check(DesktopRules.Position(-1920,1920,104,1)==-104,"left monitor right edge");
 Check(DesktopRules.Position(1920,1280,104,.5)==2508,"right monitor center");
 Check(DesktopRules.Position(-50,20,104,1)==-50,"oversized head anchored at origin");
 Check(DesktopRules.Fraction(-104,-1920,1920,104)==1,"negative monitor position roundtrip");
 Check(DesktopRules.Fraction(-2000,-1920,1920,104)==0,"out of range clamps");
 Check(DesktopRules.Snap(-1905,-1920,1920,104,18)==-1920,"snap left edge");
 Check(DesktopRules.Snap(-119,-1920,1920,104,18)==-104,"snap right edge");
 Check(DesktopRules.Snap(-150,-1920,1920,104,18)==-150,"no snap outside threshold");
 Check(DesktopRules.Snap(-100,-1920,1920,104,0)==-104,"clamp out of bounds even with zero threshold");
 Check(DesktopRules.Covers(-1920,0,0,1080,-1920,0,0,1080),"fullscreen negative monitor");
 Check(!DesktopRules.Covers(0,0,1920,1040,0,0,1920,1080),"normal work area is not fullscreen");
 Check(!DesktopRules.Covers(0,0,1920,1080,-1920,0,0,1080),"fullscreen other monitor ignored");
 Check(DesktopRules.Covers(2,2,1918,1078,0,0,1920,1080),"fullscreen tolerance");
 Check(!DesktopRules.Covers(0,0,0,0,0,0,1920,1080),"empty window rejected");
 Check(DesktopRules.Defer(true,true)&&!DesktopRules.Defer(false,true)&&!DesktopRules.Defer(true,false),"fullscreen opt-out");
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[],\"X\":123,\"Y\":456,\"Interval\":17}"))){var legacyDesktop=(State)ser.ReadObject(f);legacyDesktop.Normalize(now);Check(legacyDesktop.MonitorId==""&&legacyDesktop.MonitorX==1&&legacyDesktop.MonitorY==1&&legacyDesktop.SnapEdges&&legacyDesktop.HideFullscreen&&legacyDesktop.GlobalHotkeys&&!legacyDesktop.ClickThrough&&legacyDesktop.SnapDistance==18&&legacyDesktop.X==123&&legacyDesktop.Y==456&&legacyDesktop.Interval==17,"V1.4 desktop migration preserves old coordinates");}
 var desktop=new State{MonitorId="DISPLAY2",MonitorX=.25,MonitorY=.75,SnapEdges=false,HideFullscreen=false,GlobalHotkeys=false,ClickThrough=true,SnapDistance=32};
 using(var f=new MemoryStream()){ser.WriteObject(f,desktop);f.Position=0;var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(restored.MonitorId=="DISPLAY2"&&restored.MonitorX==.25&&restored.MonitorY==.75&&!restored.SnapEdges&&!restored.HideFullscreen&&!restored.GlobalHotkeys&&restored.ClickThrough&&restored.SnapDistance==32,"desktop settings JSON roundtrip");}
 desktop.MonitorId=null;desktop.MonitorX=double.NaN;desktop.MonitorY=-1;desktop.SnapDistance=100;desktop.Normalize(now);Check(desktop.MonitorId==""&&desktop.MonitorX==1&&desktop.MonitorY==0&&desktop.SnapDistance==64,"desktop normalization");
 var deferred=new State{Next=now.AddMinutes(-1),Smart=false};deferred.Tasks.Add(new Mission{Title="Deferred"});var before=deferred.Next;if(!DesktopRules.Defer(true,true))Rules.Acknowledge(deferred,now);Check(deferred.Next==before&&Rules.NextAlert(deferred,now)<=now,"deferred reminder stays due");
 // V1.6: migration, once-only rewards, recurrence, cosmetic gating and pet idle rules.
 var pet=new State();pet.Normalize(now);Check(pet.PetInitialized&&pet.PetHappiness==50&&pet.PetCompletions==0&&pet.PetAnimations,"fresh pet defaults");
 Check(Pet.AvailableSkins(pet).Length==6&&Pet.Unlocked(pet,"Bow")&&!Pet.Unlocked(pet,"Aurora")&&!Pet.Unlocked(pet,"Halo"),"base skins preserved and milestones locked");
 var mission=new Mission{Title="Pet mission"};pet.Tasks.Add(mission);Rules.Complete(pet,mission,now);Check(pet.PetCompletions==1&&pet.PetHappiness==58&&mission.PetCredited,"reward completion once");
 Rules.Reopen(mission);Rules.Complete(pet,mission,now.AddMinutes(1));Check(pet.PetCompletions==1&&pet.PetHappiness==58,"reopen cannot earn twice");
 pet.Tasks.Remove(mission);pet.Normalize(now);Check(pet.PetCompletions==1,"deletion retains lifetime progress");
 Check(Pet.Greet(pet,now)&&!Pet.Greet(pet,now.AddHours(1))&&pet.PetHappiness==60,"one greeting per day");
 Check(Pet.Greet(pet,now.AddDays(1))&&pet.PetHappiness==62,"next day greeting");
 Check(!Pet.Greet(pet,now),"clock rollback does not give second greeting");
 pet.PetHappiness=99;Pet.Greet(pet,now.AddDays(2));Check(pet.PetHappiness==100,"happiness capped");
 pet.Normalize(now.AddDays(300));Check(pet.PetHappiness==100,"no offline decay");
 pet.PetCompletions=5;Check(Pet.Unlocked(pet,"Halo")&&!Pet.Unlocked(pet,"Aurora"),"five completion threshold");
 pet.PetCompletions=30;Check(Pet.AvailableSkins(pet).Length==8&&Pet.AvailableAccessories(pet).Length==5,"all cosmetic unlocks");
 pet.Skin="Solar";pet.PetAccessory="Crown";pet.PetAnimations=false;using(var f=new MemoryStream()){ser.WriteObject(f,pet);f.Position=0;var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(restored.PetInitialized&&restored.PetCompletions==30&&restored.PetHappiness==100&&restored.PetLastGreet==pet.PetLastGreet&&restored.Skin=="Solar"&&restored.PetAccessory=="Crown"&&!restored.PetAnimations,"pet settings JSON roundtrip");}
 pet.PetCompletions=0;pet.PetHappiness=-10;pet.Normalize(now);Check(pet.Skin=="Pearl"&&pet.PetAccessory=="None"&&pet.PetHappiness==0,"invalid or locked cosmetics normalized");
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[{\"Title\":\"Old done\",\"Done\":true},{\"Title\":\"Old pending\",\"Done\":false}],\"Skin\":\"Mint\"}"))){var legacyPet=(State)ser.ReadObject(f);legacyPet.Normalize(now);legacyPet.Normalize(now);Check(legacyPet.PetCompletions==1&&legacyPet.PetHappiness==55&&legacyPet.Tasks[0].PetCredited&&!legacyPet.Tasks[1].PetCredited&&legacyPet.Skin=="Mint"&&legacyPet.PetAnimations,"legacy migration once, base skin preserved");}
 var repeatPet=new State();repeatPet.Normalize(now);var repeatingPet=new Mission{Due=now,Repeat="Daily"};repeatPet.Tasks.Add(repeatingPet);var repeatNext=Rules.Complete(repeatPet,repeatingPet,now);Check(repeatNext!=null&&!repeatNext.PetCredited&&repeatPet.PetCompletions==1,"recurrence gets fresh credit flag");Rules.Complete(repeatPet,repeatNext,now.AddDays(1));Check(repeatPet.PetCompletions==2,"next occurrence earns independently");
 pet.PetAnimations=true;pet.PersonalityMode="Playful";pet.PetHappiness=90;Check(Pet.IdleMood(pet,0,99)=="Scan"&&Pet.IdleMood(pet,1,99)=="Blush"&&Pet.IdleMood(pet,2,99)=="Bounce"&&Pet.IdleMood(pet,3,99)=="Hearts","new idle behavior selection");
 Check(Enumerable.Range(0,100).All(i=>Personality.Expressions.Contains(Pet.IdleMood(pet,i,i))),"all pet moods are supported");
 pet.PersonalityMode="Minimal";Check(Pet.IdleMood(pet,0,99)=="Idle","minimal personality remains quiet");pet.PersonalityMode="Calm";pet.PetAnimations=false;Check(Pet.IdleMood(pet,0,99)==Personality.IdleMood("Calm",99),"pet animation opt-out");
 Check(Personality.Resolve(true,"Reminder",true,true,true,true,"Hearts")=="Sleepy"&&Personality.Resolve(false,"Overdue",true,true,true,true,"Bounce")=="Overdue","focus and alert priority unchanged");
 // V1.7: dependencies, board, time tracking, timer and backward-compatible persistence.
 var workState=new State();workState.Normalize(now);var prereq=new Mission{Title="A"};var dependent=new Mission{Title="B",DependsOn=new System.Collections.Generic.List<string>{prereq.Id}};workState.Tasks.Add(prereq);workState.Tasks.Add(dependent);
 Check(workState.WorkMinutes==25&&workState.ShortBreakMinutes==5&&workState.LongBreakMinutes==15&&workState.LongBreakEvery==4&&workState.WorkQuiet&&workState.WorkCountdown,"work defaults");
 Check(!WorkRules.Blocked(workState,dependent)&&WorkRules.Lane(workState,dependent)=="To do","legacy prerequisite never blocks");
 Check(!WorkRules.ValidDependencies(workState,prereq.Id,new[]{dependent.Id}),"cycle rejected");
 Check(!WorkRules.ValidDependencies(workState,prereq.Id,new[]{prereq.Id}),"self dependency rejected");
 Check(!WorkRules.ValidDependencies(workState,prereq.Id,new[]{"missing"}),"missing dependency rejected");
 Check(WorkRules.ValidDependencies(workState,dependent.Id,new[]{prereq.Id}),"valid prerequisite");
 Check(!WorkRules.Blocked(workState,dependent),"completion restriction disabled");
 var timer17=new WorkClock();Check(timer17.Start(workState,"Manual",dependent,now),"legacy metadata does not prevent timer");timer17.Cancel();dependent.InProgress=false;
 Rules.Complete(workState,prereq,now);Check(!WorkRules.Blocked(workState,dependent)&&WorkRules.Lane(workState,dependent)=="To do","completion unblocks");
 Check(timer17.Start(workState,"Manual",dependent,now)&&WorkRules.Lane(workState,dependent)=="In progress","manual timer moves lane");
 Check(!timer17.Start(workState,"Focus",null,now),"one session at a time");
 timer17.Tick(workState,now.AddSeconds(20));timer17.Pause(workState,now.AddSeconds(30));timer17.Tick(workState,now.AddSeconds(90));Check(dependent.TrackedSeconds==30&&timer17.Paused,"pause excludes elapsed time");
 timer17.Resume(now.AddSeconds(90));timer17.Tick(workState,now.AddSeconds(120));Check(dependent.TrackedSeconds==60&&timer17.NeedsCheckpoint,"resume and checkpoint");timer17.Saved();Check(!timer17.NeedsCheckpoint,"checkpoint reset");timer17.Cancel();
 workState.WorkMinutes=1;Check(timer17.Start(workState,"Focus",dependent,now)&&timer17.Focus,"linked focus starts");workState.WorkFocus=true;Check(Rules.Suppressed(workState,now),"pomodoro suppresses reminders");workState.WorkFocus=false;
 Check(timer17.Tick(workState,now.AddMinutes(2))=="Focus"&&!timer17.Active&&dependent.TrackedSeconds==120&&workState.WorkSeconds==60&&workState.WorkSessions==1&&dependent.WorkSessions==1,"focus duration capped and counted once");
 Check(timer17.Tick(workState,now.AddMinutes(3))==null&&workState.WorkSessions==1,"no double count");
 workState.ShortBreakMinutes=1;timer17.Start(workState,"Short break",null,now);Check(timer17.Tick(workState,now.AddMinutes(1))=="Short break"&&workState.WorkSeconds==60,"break excluded from work time");
 workState.WorkSessions=4;Check(WorkRules.LongBreakDue(workState),"long break cadence");
 Rules.Reopen(prereq);Check(!WorkRules.Blocked(workState,dependent),"reopening prerequisite does not block");workState.Tasks.Remove(prereq);Check(WorkRules.Blockers(workState,dependent).Contains("Missing prerequisite"),"deleted prerequisite remains blocked");
 dependent.DependsOn.Clear();dependent.Repeat="Daily";dependent.Due=now;var successor17=Rules.Complete(workState,dependent,now);Check(successor17!=null&&successor17.TrackedSeconds==0&&successor17.WorkSessions==0&&successor17.DependsOn.Count==0&&!successor17.InProgress&&WorkRules.Lane(workState,dependent)=="Done","recurrence starts fresh");
 using(var f=new MemoryStream()){ser.WriteObject(f,workState);f.Position=0;var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(restored.WorkSessions==4&&restored.WorkMinutes==1&&restored.Tasks.Any(x=>x.Id==dependent.Id&&x.TrackedSeconds==120)&&!restored.WorkFocus,"work totals persist, runtime focus does not");}
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[{\"Title\":\"Old\"}]}"))){var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(restored.WorkMinutes==25&&restored.WorkQuiet&&restored.WorkCountdown&&restored.Tasks[0].DependsOn.Count==0&&restored.Tasks[0].TrackedSeconds==0,"legacy work migration");}
 // V1.8 — bilingual parsing and offline assistant rules.
 q=QuickEntry.Parse("Kiểm tra DUT ngày mai lúc 3 giờ chiều, ưu tiên cao #Work",now);Check(q.Valid&&q.Draft.Title=="Kiểm tra DUT"&&q.Draft.Due==now.Date.AddDays(1).AddHours(15)&&q.Draft.Priority=="High"&&q.Draft.Category=="Work","Vietnamese combined suffixes");
 q=QuickEntry.Parse("Gọi nhà cung cấp sau 45 phút",now);Check(q.Valid&&q.Draft.Due==now.AddMinutes(45)&&q.Draft.Title=="Gọi nhà cung cấp","Vietnamese relative time");
 q=QuickEntry.Parse("Kiểm tra thiết bị mỗi thứ hai lúc 09:00",now);Check(q.Valid&&q.Draft.Repeat=="Weekly"&&q.Draft.Due==new DateTime(2026,12,7,9,0,0),"Vietnamese weekly recurrence");
 q=QuickEntry.Parse("Báo cáo ngày kia lúc 8 giờ 30 phút sáng",now);Check(q.Valid&&q.Draft.Due==now.Date.AddDays(2).AddHours(8.5),"day after tomorrow and minute syntax");
 q=QuickEntry.Parse("Nhắc tôi làm báo cáo hôm nay lúc 12 giờ đêm",now);Check(q.Valid&&q.Draft.Title=="làm báo cáo"&&q.Draft.Due==now.Date,"midnight, keep task verb");
 q=QuickEntry.Parse("Kiểm kê mỗi 2 tháng ngày 20/12/2026 lúc 14h30",now);Check(q.Valid&&q.Draft.Title=="Kiểm kê"&&q.Draft.Repeat=="Monthly"&&q.Draft.RepeatEvery==2&&q.Draft.Due==new DateTime(2026,12,20,14,30,0),"Vietnamese date and compact hour");
 q=QuickEntry.Parse("Kiểm tra thứ sáu tuần sau",now);Check(q.Valid&&q.Draft.Due==new DateTime(2026,12,11,17,0,0),"Vietnamese next calendar week");
 q=QuickEntry.Parse("Mua đồ #Công_việc",now);Check(q.Valid&&q.Draft.Title=="Mua đồ"&&q.Draft.Category=="Công_việc"&&!q.Draft.Due.HasValue,"preserve Unicode title and hashtag");
 q=QuickEntry.Parse("Đọc tài liệu về ngày mai của dự án",now);Check(q.Valid&&q.Draft.Title=="Đọc tài liệu về ngày mai của dự án"&&!q.Draft.Due.HasValue,"literal interior words preserved");
 Check(!QuickEntry.Parse("Kiểm tra hôm nay ngày mai",now).Valid&&!QuickEntry.Parse("Kiểm tra lúc 25 giờ",now).Valid&&!QuickEntry.Parse("Kiểm tra mỗi 0 ngày",now).Valid,"Vietnamese conflicts and invalid inputs");
 Check(!QuickEntry.Parse("Kiểm tra sau 30 phút tomorrow",now).Valid,"mixed language conflicting deadline");
 q=QuickEntry.Parse("Kiểm tra lúc 3 giờ 75 phút",now);Check(!q.Valid,"invalid Vietnamese minute");
 q=QuickEntry.Parse("Kiểm tra sau 2 quý",now);Check(q.Valid&&q.Draft.Title=="Kiểm tra sau 2 quý"&&q.Warnings.Count>0,"unsupported Vietnamese relative preserved");
 var assistant=new State();Check(!assistant.BriefingEnabled&&!assistant.SpeechEnabled&&!assistant.SpeechReadDetails&&assistant.BriefingMinute==540,"safe assistant defaults");
 assistant.BriefingEnabled=true;Check(!AssistantRules.BriefingDue(assistant,now.Date.AddHours(8))&&AssistantRules.BriefingDue(assistant,now),"briefing time threshold");
 Check(AssistantRules.CanBrief(assistant,now,false,false,false)&&!AssistantRules.CanBrief(assistant,now,true,false,false)&&!AssistantRules.CanBrief(assistant,now,false,true,false)&&!AssistantRules.CanBrief(assistant,now,false,false,true),"briefing deferral");
 assistant.Enabled=false;Check(!AssistantRules.CanBrief(assistant,now,false,false,false),"disabled reminders override briefing");assistant.Enabled=true;assistant.WorkFocus=true;Check(!AssistantRules.CanBrief(assistant,now,false,false,false),"work focus override");assistant.WorkFocus=false;
 assistant.FocusUntil=now.AddMinutes(2);Check(!AssistantRules.CanBrief(assistant,now,false,false,false),"focus override");assistant.FocusUntil=null;assistant.SnoozeUntil=now.AddMinutes(2);Check(!AssistantRules.CanBrief(assistant,now,false,false,false),"snooze override");assistant.SnoozeUntil=null;
 assistant.LastBriefing=now.Date;Check(!AssistantRules.BriefingDue(assistant,now.AddHours(5))&&AssistantRules.BriefingDue(assistant,now.AddDays(1)),"one briefing per local day");
 assistant.NormalPhrase="Có {pending} việc; tiếp theo: {next}";assistant.SoonPhrase="Sắp đến hạn {soon}";assistant.OverduePhrase="Quá hạn {overdue}";Check(AssistantRules.Phrase(assistant,3,0,0,"{overdue}","fallback")=="Có 3 việc; tiếp theo: {overdue}","single pass token replacement");
 Check(AssistantRules.Phrase(assistant,3,1,2,"x","fallback")=="Quá hạn 1"&&AssistantRules.Phrase(assistant,3,0,2,"x","fallback")=="Sắp đến hạn 2","phrase urgency selection");
 assistant.NormalPhrase="";Check(AssistantRules.Phrase(assistant,0,0,0,"x","fallback")=="fallback","empty phrase uses personality fallback");
 assistant.Tasks.Add(new Mission{Title="Today",Due=now.AddHours(1)});assistant.Tasks.Add(new Mission{Title="Late",Due=now.AddDays(-1)});assistant.Tasks.Add(new Mission{Title="Finished",Done=true,CompletedAt=now});string briefing18=AssistantRules.Briefing(assistant,now);Check(briefing18.Contains("1 due today")&&briefing18.Contains("1 overdue")&&briefing18.Contains("2 pending")&&briefing18.Contains("1 completed today")&&briefing18.Contains("Next: Late"),"briefing counts and ordering");
 Check(!AssistantRules.BriefingSpeech(assistant,now).Contains("Late")&&AssistantRules.SpeechSummary(2,1,1).Contains("2 pending"),"counts only speech excludes task title");
 int minute18;Check(AssistantRules.TryMinute("09:30",out minute18)&&minute18==570&&!AssistantRules.TryMinute("25:00",out minute18),"briefing time validation");
 assistant.BriefingMinute=-1;assistant.NormalPhrase=new string('a',200);assistant.Normalize(now);Check(assistant.BriefingMinute==540&&assistant.NormalPhrase.Length==180,"normalize assistant settings");
 assistant.SpeechEnabled=true;assistant.SpeechVoice="Example Voice";using(var f=new MemoryStream()){ser.WriteObject(f,assistant);f.Position=0;var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(restored.BriefingEnabled&&!restored.SpeechEnabled&&restored.SpeechVoice=="Example Voice"&&restored.LastBriefing==now.Date&&restored.OverduePhrase=="Quá hạn {overdue}","assistant settings roundtrip");}
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[{\"Title\":\"Legacy\"}]}"))){var restored=(State)ser.ReadObject(f);restored.Normalize(now);Check(!restored.BriefingEnabled&&!restored.SpeechEnabled&&restored.BriefingMinute==540&&restored.NormalPhrase==""&&restored.Tasks.Count==1,"legacy assistant migration");}
 // V2.0 recovery and standby regression tests.
 string storage20=Path.Combine(Path.GetTempPath(),"nova-storage20-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(storage20);
 try{
  string path20=Path.Combine(storage20,"tasks.json");var store20=new StateStore(path20);var fresh20=store20.Load(now);Check(fresh20.Tasks.Count==0&&store20.RecoveryMessage==null,"first launch empty without warning");
  fresh20.Tasks.Add(new Mission{Title="Known good"});fresh20.Language="vi";store20.Save(fresh20);
  fresh20.Tasks.Add(new Mission{Title="New task"});store20.Save(fresh20);
  Check(BackupData.Read(path20,now).Tasks.Count==2&&BackupData.Read(path20+".bak",now).Tasks.Count==1,"atomic primary and previous generation");
  File.WriteAllText(path20,"{}");var recovery20=new StateStore(path20);var loaded20=recovery20.Load(now);
  Check(loaded20.Tasks.Count==1&&loaded20.Language=="vi"&&recovery20.RecoveryMessage!=null,"invalid primary recovered from validated backup");
  recovery20.Save(loaded20);Check(File.ReadAllText(Directory.GetFiles(storage20,"tasks.json.recovery-*").Single())=="{}","corrupt primary archived");
  Check(BackupData.Read(path20+".bak",now).Tasks.Single().Title=="Known good","good backup preserved after recovery save");
  File.WriteAllText(path20,"{}");File.WriteAllText(path20+".bak","{}");BackupData.Write(path20+".previous",loaded20);
  var last20=new StateStore(path20);Check(last20.Load(now).Tasks.Count==1,"legacy previous generation fallback");
  File.WriteAllText(path20+".previous","{}");var broken20=new StateStore(path20);Check(broken20.Load(now).Tasks.Count==0&&broken20.RecoveryMessage!=null&&File.ReadAllText(path20)=="{}","all invalid files retained on load");
 }finally{Directory.Delete(storage20,true);}
 var clock20=new WorkClock();var session20=new State();var mission20=new Mission{Title="Timing"};session20.Tasks.Add(mission20);
 Check(clock20.Start(session20,"Manual",mission20,now),"standby test start");clock20.Tick(session20,now.AddSeconds(2));
 Check(clock20.PauseAfterGap(now.AddMinutes(10))&&clock20.Paused&&mission20.TrackedSeconds==2,"long scheduler gap paused without fabricated time");
 clock20.Resume(now.AddMinutes(11));clock20.Tick(session20,now.AddMinutes(11).AddSeconds(3));Check(mission20.TrackedSeconds==5,"resume after gap only counts new time");
 clock20.PauseForStandby(session20,now.AddMinutes(11).AddSeconds(4));Check(clock20.Paused&&mission20.TrackedSeconds==6,"normal standby saves accrued time");
 clock20.DiscardGap(now.AddHours(2));clock20.Resume(now.AddHours(2));clock20.Tick(session20,now.AddHours(2).AddSeconds(1));Check(mission20.TrackedSeconds==7,"locked duration excluded");
 // V2.1: independent three-lane cards and simple reminders.
 var simple=new State{Interval=45,Enabled=false,Smart=true,BriefingEnabled=true,SpeechEnabled=true,FocusUntil=now.AddHours(1),SnoozeUntil=now.AddHours(1),ClickThrough=true};
 var card=new Mission{Title="Legacy recurring",Repeat="Weekly",Due=now.AddMinutes(-1),Notes="keep"};card.DependsOn.Add("missing");card.Subtasks.Add(new Subtask{Title="legacy checklist"});simple.Tasks.Add(card);
 SimpleRules.Configure(simple,now);Check(!simple.Smart&&!simple.BriefingEnabled&&!simple.SpeechEnabled&&!simple.FocusUntil.HasValue&&!simple.SnoozeUntil.HasValue&&!simple.ClickThrough,"simple mode disables legacy automatic behavior");
 Check(!simple.Enabled&&simple.Interval==45&&SimpleRules.Next(simple)==DateTime.MaxValue,"paused setting and interval survive migration");simple.Enabled=true;
 Check(SimpleRules.Next(simple)==now.AddMinutes(45),"simple reminder cadence");
 Check(SimpleRules.Lane(card)==SimpleRules.Todo&&SimpleRules.Overdue(card,now),"overdue to-do card");
 Check(SimpleRules.Move(card,SimpleRules.Doing,now)&&card.InProgress&&SimpleRules.Lane(card)==SimpleRules.Doing,"move into progress despite legacy dependency");
 Check(SimpleRules.Move(card,SimpleRules.Done,now)&&card.Done&&!card.InProgress&&card.CompletedAt==now&&card.DueAtCompletion==card.Due,"completion records original due date");
 Check(simple.Tasks.Count==1&&card.Repeat=="Weekly"&&card.DependsOn.Count==1&&card.Subtasks.Count==1&&card.Notes=="keep","legacy metadata kept without recurrence or blocking");
 Check(!SimpleRules.Overdue(card,now)&&SimpleRules.Next(simple)==DateTime.MaxValue,"done cards do not remind");
 Check(!SimpleRules.Move(card,SimpleRules.Done,now)&&!SimpleRules.Move(card,"Blocked",now),"duplicate and invalid lane rejected");
 Check(SimpleRules.Move(card,SimpleRules.Todo,now)&&!card.CompletedAt.HasValue&&!card.DueAtCompletion.HasValue&&!card.Done,"reopen clears completion fields");
 var modular=new State();modular.Normalize(now);Check(modular.SmartModule&&modular.AdvancedModule&&modular.CalendarModule&&modular.InsightsModule&&modular.FocusModule&&modular.PetModule&&modular.CompanionModule,"all selected modules default on");
 modular.QuietHours=true;modular.QuietStart=22*60;modular.QuietEnd=7*60;Check(Modular.Quiet(modular,now.Date.AddHours(23))&&Modular.Quiet(modular,now.Date.AddHours(6))&&!Modular.Quiet(modular,now),"quiet hours cross midnight");modular.QuietHours=false;
 var mt=new Mission{Title="Personal",Due=now.AddDays(1),PersonalReminder=now.AddMinutes(2),Pinned=true,Repeat="Daily"};mt.Tags.Add("Work");mt.Attachments.Add("C:\\Test.txt");modular.Tasks.Add(mt);modular.SmartModule=false;modular.Next=now.AddMinutes(30);Check(Rules.NextAlert(modular,now)==now.AddMinutes(2),"individual alarm works independently of smart module");Rules.Acknowledge(modular,now.AddMinutes(2));Check(Modular.PersonalAt(mt)==DateTime.MaxValue,"personal reminder fires once");Modular.Reschedule(mt,now.AddDays(2));Check(mt.PersonalReminder==now.AddDays(1).AddMinutes(2)&&Modular.PersonalAt(mt)!=DateTime.MaxValue,"reschedule retains reminder offset and rearms");
 var undo=new TaskUndo();undo.Record(modular);Check(Modular.Move(modular,mt,SimpleRules.Done,now)&&modular.Tasks.Count==2,"recurrence creates successor");Check(modular.Tasks[1].Tags.Contains("Work")&&modular.Tasks[1].Attachments.Count==1,"recurrence preserves tags and attachments");Check(undo.Apply(modular,false)&&modular.Tasks.Count==1&&!modular.Tasks[0].Done,"undo completion removes generated occurrence");Check(undo.Apply(modular,true)&&modular.Tasks.Count==2&&modular.Tasks[0].Done,"redo completion restores occurrence");
 var template=Modular.Template(modular.Tasks[0]);Check(!template.Done&&!template.Due.HasValue&&template.Repeat=="Daily"&&template.Tags.Contains("Work"),"template resets dates and history but retains recurrence choice");
 var noAuto=new State{AdvancedModule=false,PetModule=false,ModularVersion=22};var nt=new Mission{Title="Disabled modules",Repeat="Daily",Due=now};noAuto.Tasks.Add(nt);Rules.Complete(noAuto,nt,now);Check(noAuto.Tasks.Count==1&&nt.Done&&noAuto.PetCompletions==0,"disabled modules stop recurrence and rewards");
 using(var f=new MemoryStream()){modular.Templates.Add(template);modular.Tasks[0].Archived=true;ser.WriteObject(f,modular);f.Position=0;var loaded=(State)ser.ReadObject(f);loaded.Normalize(now);Check(loaded.Tasks[0].Archived&&loaded.Tasks[0].Pinned&&loaded.Templates[0].Repeat=="Daily"&&!loaded.SmartModule,"new fields and disabled modules survive JSON roundtrip");}
 Check(Modular.Today(new Mission{Due=now.AddDays(-1)},now)&&!Modular.Today(new Mission{Due=now.AddDays(1)},now),"Today includes overdue and excludes future tasks");
 // V2.3 renderer and pose policy.
 Check(LivingRules.Normalize(null)=="Auto"&&LivingRules.Normalize("invalid")=="Auto","invalid renderer defaults to Auto");
 Check(!LivingRules.Use3D("Auto",0)&&LivingRules.Use3D("Auto",1)&&LivingRules.Use3D("Auto",2),"auto tier policy");
 Check(!LivingRules.Use3D("Cached 3D",2)&&LivingRules.Use3D("Real-time 3D",0),"explicit render overrides");
 Check(LivingRules.Interval(true,"Calm",true)==83&&LivingRules.Interval(true,"Playful",true)==50&&LivingRules.Interval(false,"Playful",true)==500&&LivingRules.Interval(true,"Minimal",true)==500,"render cadence");
 double ly,lp,lx,le;LivingRules.Target("Idle",true,1,0,out ly,out lp,out lx,out le);Check(ly>0&&ly<=22&&lx>0&&lp==0,"track right");
 LivingRules.Target("Idle",true,0,1,out ly,out lp,out lx,out le);Check(lp>0&&lp<=13&&le>0,"track down");
 LivingRules.Target("Idle",true,4,0,out ly,out lp,out lx,out le);Check(ly==0&&lx==0,"distant cursor ignored");
 LivingRules.Target("Overdue",true,1,1,out ly,out lp,out lx,out le);Check(ly==0&&lp==0,"reminder centers head");
 LivingRules.Target("LookLeft",false,0,0,out ly,out lp,out lx,out le);Check(ly<0&&lx<0,"idle head turn independent of tracking");
 Check(LivingRules.Approach(0,20,.1)>0&&LivingRules.Approach(0,20,.1)<20&&LivingRules.Approach(5,20,0)==5,"bounded smooth pose");
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[],\"ModularVersion\":22}"))){var old23=(State)ser.ReadObject(f);old23.Normalize(now);Check(old23.RobotRenderer=="Auto"&&old23.RobotTracking,"V2.2 migration defaults");}
 var settings23=new State{RobotRenderer="Cached 3D",RobotTracking=false};using(var f=new MemoryStream()){ser.WriteObject(f,settings23);f.Position=0;var loaded23=(State)ser.ReadObject(f);loaded23.Normalize(now);Check(loaded23.RobotRenderer=="Cached 3D"&&!loaded23.RobotTracking,"renderer settings roundtrip");}
 // V2.4 panel placement and opacity policies.
 var p24=DesktopRules.Panel(0,0,1920,1040,1780,900,128,128,320,240,"Auto");
 Check(p24.Side=="Above"&&p24.X>=0&&p24.X+p24.W<=1920&&p24.Y+p24.H<=900,"bottom-right panel stays above and inside screen");
 p24=DesktopRules.Panel(-1920,-100,1920,1040,-1910,-90,128,128,320,240,"Auto");Check(p24.Side=="Below"&&p24.X>=-1920&&p24.Y>=46,"negative origin monitor placement");
 p24=DesktopRules.Panel(0,0,1000,800,400,300,128,128,300,200,"Right");Check(p24.Side=="Right"&&p24.X==536,"preferred side when it fits");
 p24=DesktopRules.Panel(0,0,600,300,470,172,128,128,320,420,"Below");Check(p24.Side=="Left"&&p24.H<=300&&p24.X+p24.W<=462,"preferred side fallback and scroll height");
 p24=DesktopRules.Panel(0,0,128,128,0,0,128,128,320,240,"Auto");Check(p24.W==0&&p24.H==0,"tiny area returns no panel rather than overlap");
 var polish=new State{RobotOpacity=80,IdleOpacity=55,IdleDimSeconds=45};Check(DesktopRules.Opacity(polish,false,44)==.8&&DesktopRules.Opacity(polish,false,45)==.55&&DesktopRules.Opacity(polish,true,500)==1,"idle dim and instant attention");
 polish.RobotOpacity=30;Check(DesktopRules.Opacity(polish,false,60)==.3,"dimming never increases base opacity");polish.IdleDimming=false;Check(DesktopRules.Opacity(polish,false,500)==.3,"disabled dimming retains normal opacity");
 Check(DesktopRules.MiniAllowed(true,true,true,false,false)&&!DesktopRules.MiniAllowed(true,true,true,false,true)&&!DesktopRules.MiniAllowed(true,true,true,true,false)&&!DesktopRules.MiniAllowed(false,true,true,false,false),"mini respects reminder and suppression");
 polish.RobotOpacity=-20;polish.IdleOpacity=150;polish.IdleDimSeconds=0;polish.MiniLimit=100;polish.PanelSide="invalid";DesktopRules.Normalize(polish);Check(polish.RobotOpacity==30&&polish.IdleOpacity==100&&polish.IdleDimSeconds==5&&polish.MiniLimit==12&&polish.PanelSide=="Auto","polish settings normalized");
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[],\"ModularVersion\":22}"))){var old24=(State)ser.ReadObject(f);old24.Normalize(now);Check(old24.RobotOpacity==100&&old24.IdleOpacity==55&&old24.IdleDimSeconds==45&&old24.MiniLimit==6&&old24.IdleDimming&&old24.DesktopTransitions&&!old24.MiniExpanded&&old24.PanelSide=="Auto","legacy migration defaults");}
 polish.MiniExpanded=true;polish.PanelSide="Left";polish.DesktopTransitions=false;using(var f=new MemoryStream()){ser.WriteObject(f,polish);f.Position=0;var loaded24=(State)ser.ReadObject(f);loaded24.Normalize(now);Check(loaded24.MiniExpanded&&loaded24.PanelSide=="Left"&&!loaded24.DesktopTransitions&&loaded24.RobotOpacity==30,"desktop settings roundtrip");}
 // V2.5 workspace integration. No WPF dependency.
 var ws25=new State();ws25.Normalize(now);Check(ws25.Boards.Count==1&&Workspace.Current(ws25).Id==Workspace.DefaultId&&Workspace.Lanes(Workspace.Current(ws25)).Count()==3,"default workspace and three fixed lanes");
 using(var f=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[{\"Title\":\"Legacy\",\"InProgress\":true},{\"Title\":\"Legacy completed\",\"Done\":true}],\"ModularVersion\":22}"))){var legacy25=(State)ser.ReadObject(f);legacy25.Normalize(now);Check(legacy25.Tasks.All(x=>x.BoardId==Workspace.DefaultId)&&Workspace.Lane(legacy25,legacy25.Tasks[0])==SimpleRules.Doing&&Workspace.Lane(legacy25,legacy25.Tasks[1])==SimpleRules.Done,"legacy migration preserves status in General");}
 var work25=Workspace.AddBoard(ws25,"Work");var personal25=Workspace.AddBoard(ws25,"Personal");Check(work25!=null&&personal25!=null&&Workspace.AddBoard(ws25," work ")==null,"unique board names");
 Check(Workspace.RenameBoard(ws25,personal25,"Home")&&!Workspace.RenameBoard(ws25,personal25,"Work"),"board rename validation");
 var waiting25=Workspace.AddColumn(work25,"Waiting");var review25=Workspace.AddColumn(work25,"Review");Check(waiting25!=null&&review25!=null&&Workspace.AddColumn(work25,"Done")==null&&Workspace.AddColumn(work25," waiting ")==null,"reserved and duplicate column names rejected");
 Check(Workspace.ReorderColumn(work25,review25,-1)&&Workspace.Lanes(work25).Select(x=>x.Name).SequenceEqual(new[]{"To do","In progress","Review","Waiting","Done"}),"custom column ordering preserves fixed lanes");
 Check(Workspace.RenameColumn(work25,review25,"QA")&&!Workspace.RenameColumn(work25,review25,"Waiting"),"custom column rename validation");
 var wt25=new Mission{Title="Workspace task",BoardId=work25.Id,Due=now.AddMinutes(5),Repeat="Daily",RepeatEvery=1};ws25.Tasks.Add(wt25);Check(Workspace.Move(ws25,wt25,waiting25.Id,now)&&wt25.InProgress&&!wt25.Done&&Workspace.Lane(ws25,wt25)==waiting25.Id,"custom lane is active work");
 Check(!Workspace.Move(ws25,wt25,"col-missing",now)&&Workspace.Move(ws25,wt25,review25.Id,now)&&Workspace.Lane(ws25,wt25)==review25.Id,"valid custom-to-custom move only");
 Check(Rules.NextAlert(ws25,now)<=now&&Workspace.Move(ws25,wt25,SimpleRules.Todo,now)&&wt25.ColumnId==null&&!wt25.InProgress,"global reminders and move back to todo");
 Check(Workspace.Move(ws25,wt25,waiting25.Id,now)&&Workspace.Move(ws25,wt25,SimpleRules.Done,now),"complete recurring task from custom column");var successor25=ws25.Tasks.First(x=>x.Id==wt25.NextOccurrenceId);Check(successor25.BoardId==work25.Id&&!successor25.Done&&Workspace.Lane(ws25,successor25)==SimpleRules.Todo&&wt25.ColumnId==null,"recurrence remains on same board in To do");
 var undo25=new TaskUndo();Workspace.Move(ws25,successor25,waiting25.Id,now);undo25.Record(ws25);Check(Workspace.RemoveColumn(ws25,work25,waiting25)&&successor25.ColumnId==null&&successor25.InProgress,"column removal preserves tasks and active status");
 Check(undo25.Apply(ws25,false)&&Workspace.Lane(ws25,ws25.Tasks.First(x=>x.Id==successor25.Id))==waiting25.Id,"undo restores deleted column and card");Check(undo25.Apply(ws25,true)&&Workspace.Lane(ws25,ws25.Tasks.First(x=>x.Id==successor25.Id))==SimpleRules.Doing,"redo column removal");
 successor25=ws25.Tasks.First(x=>x.Id==successor25.Id);work25=Workspace.Find(ws25,work25.Id);personal25=Workspace.Find(ws25,personal25.Id);Check(Workspace.Transfer(ws25,successor25,personal25.Id)&&successor25.InProgress&&successor25.Due.HasValue&&!Workspace.Transfer(ws25,successor25,"missing"),"transfer preserves active status and due date");
 ws25.SelectedBoardId=personal25.Id;undo25.Record(ws25);Check(Workspace.DeleteBoard(ws25,personal25)&&successor25.BoardId==Workspace.DefaultId&&ws25.SelectedBoardId==Workspace.DefaultId&&!Workspace.DeleteBoard(ws25,Workspace.Current(ws25)),"board deletion is non-destructive and default protected");
 Check(undo25.Apply(ws25,false)&&ws25.Tasks.First(x=>x.Id==successor25.Id).BoardId==personal25.Id,"undo board deletion restores membership");
 ws25.SelectedBoardId=work25.Id;using(var f=new MemoryStream()){ser.WriteObject(f,ws25);f.Position=0;var round25=(State)ser.ReadObject(f);round25.Normalize(now);Check(round25.SelectedBoardId==work25.Id&&round25.Boards.Count==3&&Workspace.Find(round25,work25.Id).Columns[0].Name=="QA"&&round25.Tasks.Count==2,"workspace JSON roundtrip");}
 var orphan25=new Mission{BoardId="unknown",ColumnId="col-unknown",InProgress=true};ws25.Tasks.Add(orphan25);ws25.Normalize(now);Check(orphan25.BoardId==Workspace.DefaultId&&orphan25.ColumnId==null&&orphan25.InProgress,"orphan board repaired without dropping task");
 using(var sw=new StringWriter()){Productivity.WriteCsv(sw,ws25.Tasks,ws25);Check(sw.ToString().Contains("Board,Workflow column")&&sw.ToString().Contains("\"Work\""),"CSV includes board names and workflow columns");}
 Check(ThemeRules.Normalize(null)=="Ocean"&&ThemeRules.Normalize("bad")=="Ocean","theme migration fallback");
 Check(ThemeRules.Accents.All(x=>ThemeRules.Normalize(x)==x),"supported accent names");
 Check(ThemeRules.Accents.Select(x=>ThemeRules.Accent(x,false)).Distinct().Count()==6,"distinct accents");
 Check(ThemeRules.Accents.All(x=>ThemeRules.Contrast(0xFFFFFF,ThemeRules.Accent(x,false))>=4.5&&ThemeRules.Contrast(ThemeRules.OnAccent(true),ThemeRules.Accent(x,true))>=4.5),"accent text contrast");
 Check(ThemeRules.Fraction(0,0)==0&&ThemeRules.Fraction(2,4)==.5&&ThemeRules.Fraction(5,4)==1&&ThemeRules.Fraction(-1,4)==0,"completion progress bounds");
 Check(ThemeRules.Blend(0,0xFFFFFF,0)==0&&ThemeRules.Blend(0,0xFFFFFF,1)==0xFFFFFF,"blend endpoints");
 var theme26=new State{UiAccent="Mint",DarkTheme=true};using(var f=new MemoryStream()){ser.WriteObject(f,theme26);f.Position=0;var restored26=(State)ser.ReadObject(f);restored26.Normalize(now);Check(restored26.UiAccent=="Mint"&&restored26.DarkTheme,"theme JSON roundtrip");}
 Check(ThemeRules.Accents.All(x=>ThemeRules.Contrast(ThemeRules.Accent(x,true),0x142337)>=4.5),"neon against dark surface");
 Check(PerformanceRules.Key("a:b","c")!=PerformanceRules.Key("a","b:c"),"cache key separator safety");
 var perf27=new State();var pt27=new Mission{Title="first",Due=now.AddSeconds(1)};perf27.Tasks.Add(pt27);string key27=PerformanceRules.CardKey(perf27,pt27,now);Check(key27==PerformanceRules.CardKey(perf27,pt27,now),"stable card key");Check(key27!=PerformanceRules.CardKey(perf27,pt27,now.AddSeconds(1)),"due crossing invalidates card");pt27.Title="edited";Check(key27!=PerformanceRules.CardKey(perf27,pt27,now),"edit invalidates card");
 Check(PerformanceRules.NextDeadline(perf27.Tasks,now)==now.AddSeconds(1)&&PerformanceRules.RefreshDue(now,now.AddSeconds(1),now.AddSeconds(1))&&!PerformanceRules.RefreshDue(now,now.AddSeconds(1),now),"deadline refresh gate");
 Check(PerformanceRules.RefreshDue(now,DateTime.MaxValue,now.AddSeconds(-1))&&PerformanceRules.RefreshDue(now,DateTime.MaxValue,now.AddDays(1)),"clock rollback and midnight");
 var rng27=new Random(27);var many27=Enumerable.Range(0,1000).Select(i=>new Mission{Id=i.ToString(),Pinned=i%7==0,Done=i%5==0,Archived=i%11==0,Due=i%13==0?(DateTime?)null:now.AddMinutes(rng27.Next(100))}).ToList();
 for(int k27=0;k27<=12;k27++){int cnt27;var top27=PerformanceRules.MiniTasks(many27,k27,out cnt27);var expected27=many27.Where(x=>!x.Done&&!x.Archived).OrderByDescending(x=>x.Pinned).ThenBy(x=>x.Due??DateTime.MaxValue).ThenBy(x=>x.Id);Check(cnt27==expected27.Count()&&top27.SequenceEqual(expected27.Take(k27)),"bounded mini ordering "+k27);}
 Check(LivingRules.AdaptiveInterval(true,"Calm",true,false,true)==250&&LivingRules.AdaptiveInterval(true,"Playful",true,false,true)==125,"dimmed adaptive cadence");
 Check(LivingRules.AdaptiveInterval(true,"Calm",true,true,false)==500&&LivingRules.AdaptiveInterval(true,"Playful",true,false,false)==50,"suppressed and active cadence");
 // V3.0.1 compact card cache: notes beyond the old truncation still invalidate tooltips.
 pt27.Notes=new string('a',200)+"X";string noteKey301=PerformanceRules.CardKey(perf27,pt27,now);pt27.Notes=new string('a',200)+"Y";Check(noteKey301!=PerformanceRules.CardKey(perf27,pt27,now),"full note changes invalidate compact card tooltip");
 // V3.0 release reliability.
 var rollback30=new State{Interval=30,Next=now.AddHours(3)};var rt30=new Mission{Title="Clock",Due=now.AddHours(2),LastAlert=now.AddHours(1),PersonalReminder=now.AddMinutes(-2),PersonalAlerted=now.AddMinutes(-1)};rollback30.Tasks.Add(rt30);
 Check(ReleaseRules.RebaseClock(rollback30,now.AddHours(1),now)&&rollback30.Next==now.AddMinutes(30)&&rt30.LastAlert==now,"rollback rebases regular and smart cadence");
 Check(rt30.Due==now.AddHours(2)&&rt30.PersonalAlerted==now.AddMinutes(-1),"rollback preserves deadlines and delivered personal alerts");
 Check(!ReleaseRules.RebaseClock(rollback30,now,now.AddSeconds(-1))&&!ReleaseRules.RebaseClock(rollback30,now,now.AddMinutes(1)),"normal clock and small corrections ignored");
 Check(ReleaseRules.IsDailyBackupName("NOVA-20261207.json")&&!ReleaseRules.IsDailyBackupName("NOVA-20260230.json")&&!ReleaseRules.IsDailyBackupName("NOVA-20261207.json.invalid"),"daily backup filenames validated");
 string dir30=Path.Combine(Path.GetTempPath(),"nova-release-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir30);try{var data30=Path.Combine(dir30,"tasks.json");var daily30=Path.Combine(dir30,"DailyBackups");Directory.CreateDirectory(daily30);File.WriteAllText(data30,"{}");File.WriteAllText(Path.Combine(daily30,"NOVA-20261207.json"),"{}");BackupData.Write(Path.Combine(daily30,"NOVA-20261206.json"),rollback30);BackupData.Write(Path.Combine(daily30,"NOVA-20261205.json"),new State());var recover30=new StateStore(data30);var result30=recover30.Load(now);Check(result30.Tasks.Count==1&&recover30.RecoveryMessage.Contains("NOVA-20261206.json"),"newest valid daily backup fallback");recover30.Save(result30);Check(BackupData.Read(data30,now).Tasks.Count==1&&Directory.GetFiles(dir30,"tasks.json.recovery-*").Length==1,"daily recovery preserves damaged primary");Check(File.ReadAllText(Path.Combine(daily30,"NOVA-20261207.json"))=="{}","daily recovery leaves corrupt backup intact");}finally{Directory.Delete(dir30,true);}
 var alarms30=new State{Interval=30,Smart=false};var a30=new Mission{Title="First alarm",PersonalReminder=now};var b30=new Mission{Title="Second alarm",PersonalReminder=now};alarms30.Tasks.AddRange(new[]{a30,b30});ReleaseRules.AcknowledgeDisplayed(alarms30,now,a30.Id);Check(a30.PersonalAlerted==now&&!b30.PersonalAlerted.HasValue&&Rules.NextAlert(alarms30,now)<=now,"simultaneous personal reminders are not silently consumed");ReleaseRules.AcknowledgeDisplayed(alarms30,now,b30.Id);Check(b30.PersonalAlerted==now&&Rules.NextAlert(alarms30,now)==now.AddMinutes(30),"second personal reminder delivered independently");
 // V3.1 Alpha 1: movement, input interruption, bounds, saved settings and preview update policy.
 var wanderState31=new State();Check(!wanderState31.WanderEnabled&&wanderState31.WanderReturnHome&&wanderState31.WanderIdleMinutes==5&&wanderState31.WanderSpeed==40,"wandering is opt-in with safe defaults");
 wanderState31.WanderSpeed=999;wanderState31.WanderIdleMinutes=0;wanderState31.WanderArea="bad";wanderState31.WanderFrequency=null;WanderRules.Normalize(wanderState31);Check(wanderState31.WanderSpeed==100&&wanderState31.WanderIdleMinutes==1&&wanderState31.WanderArea=="Screen edges"&&wanderState31.WanderFrequency=="Occasionally","wandering settings normalized");
 using(var legacy31=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[]}"))){var loaded31=(State)new DataContractJsonSerializer(typeof(State)).ReadObject(legacy31);loaded31.Normalize(now);Check(!loaded31.WanderEnabled&&loaded31.WanderReturnHome&&loaded31.WanderIdleMinutes==5&&loaded31.WanderSpeed==40,"legacy JSON keeps safe wandering defaults");}
 Check(WanderRules.IdleMilliseconds(10u,uint.MaxValue-9u)==20u,"input tick rollover");
 Check(WanderRules.RushSpeed(40)==240&&WanderRules.RushSpeed(100)==500,"return speed bounded");
 var home31=new WanderRules.Point(-160,600);var dest31=new WanderRules.Point(-400,600);var middle31=new WanderRules.Point(-160,500);var motion31=new WanderMotion();motion31.Start(new[]{home31,dest31},true);motion31.Tick(.25,40);Check(motion31.Active&&Math.Abs(motion31.Position.X+170)<.00001,"outbound position and speed");
 Check(motion31.Rush()&&!motion31.Rush(),"activity interrupts only once");motion31.Tick(.25,40);Check(!motion31.Active&&motion31.Position.Distance(home31)<.00001,"rush returns exactly home");
 motion31.Start(new[]{home31,middle31,dest31},true);for(int i31=0;i31<2000&&motion31.Active;i31++)motion31.Tick(.1,40);Check(!motion31.Active&&motion31.Position.Distance(home31)<.00001,"normal return retraces route");
 motion31.Start(new[]{home31,new WanderRules.Point(-170,600)},false);motion31.Tick(.25,40);for(int j31=0;j31<40;j31++)motion31.Tick(.25,40);Check(motion31.Mode==WanderMotion.Phase.Exploring,"no automatic return waits for user");motion31.Rush();motion31.Tick(.25,40);Check(!motion31.Active,"input always returns even if automatic return disabled");
 // Hotfix 1: repeat the complete motion/schedule cycle and retry without user activity.
 var schedule31hf=new WanderSchedule();var repeat31hf=new WanderMotion();var rng31hf=new Random(31);double clock31hf=0;bool repeated31hf=true;
 for(int cycle31hf=0;cycle31hf<5;cycle31hf++){repeated31hf &= schedule31hf.Ready(clock31hf);repeat31hf.Start(new[]{home31,dest31},true);for(int step31hf=0;step31hf<2000&&repeat31hf.Active;step31hf++){repeat31hf.Tick(.1,60);clock31hf+=.1;}repeated31hf &= !repeat31hf.Active&&repeat31hf.Position.Distance(home31)<.00001;schedule31hf.Complete(clock31hf,WanderRules.TestFrequency,rng31hf);repeated31hf &= !schedule31hf.Ready(clock31hf+9.9)&&schedule31hf.Ready(schedule31hf.Due);clock31hf=schedule31hf.Due;}
 Check(repeated31hf,"five consecutive trips rearm after normal return without input");
 schedule31hf.Retry(clock31hf,WanderRules.TestFrequency);Check(!schedule31hf.Ready(clock31hf+2)&&schedule31hf.Ready(clock31hf+3),"test route retry is bounded");
 schedule31hf.Reset();Check(schedule31hf.Ready(clock31hf),"settings reset clears previous cooldown");
 Check(WanderRules.IdleThresholdMilliseconds(WanderRules.TestFrequency,30)==5000&&WanderRules.IdleThresholdMilliseconds("Frequently",1)==60000,"test idle threshold only overrides test frequency");
 Check(WanderRules.DelaySeconds(WanderRules.TestFrequency,rng31hf)==10&&WanderRules.RetrySeconds("Frequently")==30,"test repeat does not change normal route retry");
 var obs31=new WanderRules.Box(-300,400,-200,500);Check(!WanderRules.SafeSegment(new WanderRules.Point(-400,450),new WanderRules.Point(-100,450),obs31,40,40)&&WanderRules.SafeSegment(new WanderRules.Point(-400,550),new WanderRules.Point(-100,550),obs31,40,40),"foreground avoidance includes footprint");
 var rng31=new Random(3101);var area31=new WanderRules.Box(-1920,0,0,1040);var anchor31=new WanderRules.Point(-128,912);int paths31=0;bool allBounds31=true,allBottom31=true;foreach(var mode31 in WanderRules.Areas)for(int sample31=0;sample31<300;sample31++){var route31=WanderRules.Route(anchor31,area31,128,128,mode31,new WanderRules.Box(),rng31);if(route31==null)continue;paths31++;allBounds31 &= route31.All(q31=>q31.X>=area31.L&&q31.X+128<=area31.R&&q31.Y>=area31.T&&q31.Y+128<=area31.B);if(mode31=="Bottom edge")allBottom31 &= route31.Last().Y==912;}
 Check(paths31>800&&allBounds31&&allBottom31,"900 randomized routes stay within monitor and respect bottom edge");
 Check(WanderRules.Route(anchor31,area31,128,128,"Entire screen",area31,rng31)==null,"no route through maximized foreground window");
 Check(UpdateRules.NewerStable(new Version(3,1,0,0),new Version(3,1,0,0),true)&&!UpdateRules.NewerStable(new Version(3,1,0,0),new Version(3,1,0,0),false)&&!UpdateRules.NewerStable(new Version(3,0,4,0),new Version(3,1,0,0),true),"preview can upgrade to matching final without downgrade");
 // V3.1 Alpha 2: interaction arbitration and direction-aware return animation.
 var taps312=new TapSequence();Check(taps312.Tap(10,100,100,.5,8,8)==TapAction.None&&taps312.Pending&&taps312.Poll(10.49)==TapAction.None&&taps312.Poll(10.5)==TapAction.Single&&!taps312.Pending,"single click delayed once by system interval");
 Check(taps312.Tap(20,100,100,.5,8,8)==TapAction.None&&taps312.Tap(20.2,102,99,.5,8,8)==TapAction.Double&&taps312.Poll(20.3)==TapAction.None&&!taps312.Pending,"double click never toggles dashboard");
 Check(taps312.Tap(20.4,102,100,.5,8,8)==TapAction.Repeated&&taps312.Tap(20.6,102,100,.5,8,8)==TapAction.Repeated&&taps312.Poll(21.2)==TapAction.None,"third and later taps do not enqueue a single");
 Check(taps312.Tap(22,100,100,.5,8,8)==TapAction.None&&taps312.Tap(22.1,120,100,.5,8,8)==TapAction.Single&&taps312.Poll(22.7)==TapAction.Single,"far apart clicks remain separate singles");
 taps312.Tap(24,100,100,.5,8,8);taps312.Reset();Check(taps312.Poll(25)==TapAction.None,"drag or hide cancels pending click");
 var hover312=new HoverPet();hover312.Enter(1);Check(!hover312.Tick(2.99,true)&&hover312.Tick(3,true)&&!hover312.Tick(30,true),"one pet reaction per continuous hover");hover312.Reset();hover312.Enter(40);Check(hover312.Tick(42,true)&&!hover312.Tick(42.1,true),"hover can rearm on new entry");hover312.Tick(43,false);Check(!hover312.Tick(44,true)&&hover312.Tick(46,true),"blocked hover resets dwell");
 Check(new State().InteractiveTouch,"interactive touch enabled for new installations");using(var stream312=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[]}"))){var legacy312=(State)new DataContractJsonSerializer(typeof(State)).ReadObject(stream312);legacy312.Normalize(now);Check(legacy312.InteractiveTouch,"existing data gets interactive touch default");}
 var startPose312=InteractionRules.DuringRush(0,300,1,0);var fastPose312=InteractionRules.DuringRush(.5,300,1,0);var brakePose312=InteractionRules.DuringRush(.7,5,1,0);var leftPose312=InteractionRules.DuringRush(.5,300,-1,0);
 Check(startPose312.Mood=="Startled"&&startPose312.Surprise==1&&startPose312.Trail==0,"startled pose precedes rush");
 Check(fastPose312.Mood=="Rush"&&fastPose312.Lean>0&&leftPose312.Lean<0&&fastPose312.Trail>.9,"rush leans and trails in travel direction");
 Check(brakePose312.Lean<0&&brakePose312.Trail<fastPose312.Trail,"arrival braking reverses lean and fades trails");
 Check(InteractionRules.AfterRush(.15).Mood=="Relieved"&&InteractionRules.AfterRush(.15).OffsetY<0&&InteractionRules.AfterRush(1.15).Mood==null&&InteractionRules.AfterRush(1.15).Scale==1,"relieved bounce returns to neutral");
 Check(InteractionRules.RushVelocity(240,0,300)<InteractionRules.RushVelocity(240,.5,300)&&InteractionRules.RushVelocity(240,.5,5)>0&&InteractionRules.RushVelocity(240,.5,5)<240,"return accelerates and brakes with nonzero speed floor");
 bool arrivals312=true;var rng312=new Random(312);for(int sample312=0;sample312<250;sample312++){double x312=(rng312.NextDouble()-.5)*800,y312=(rng312.NextDouble()-.5)*800;var m312=new WanderMotion();var h312=new WanderRules.Point(-100,500);var d312=new WanderRules.Point(h312.X+x312,h312.Y+y312);m312.Start(new[]{h312,d312},false);for(int k312=0;k312<2000&&m312.Mode!=WanderMotion.Phase.Exploring;k312++)m312.Tick(.1,100);m312.Rush();for(int k312=0;k312<2000&&m312.Active;k312++){double before312=m312.Position.Distance(h312);m312.Tick(.033,40);arrivals312 &= m312.Position.Distance(h312)<=before312+1e-8;}arrivals312 &= !m312.Active&&m312.Position.Distance(h312)<1e-8;}
 Check(arrivals312,"250 rush trajectories reach exact home without overshoot");
 // V3.1 Alpha 3: holiday boundaries, priority, persistence and safe fallback.
 Check(new State().SeasonMode=="Auto"&&new State().SeasonIntensity=="Festive"&&new State().SeasonParticles,"seasonal defaults");
 Check(SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,11,30,23,59,59))=="Classic"&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,12,1))=="Christmas"&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,12,26,23,59,59))=="Christmas"&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,12,27))=="Classic","Christmas inclusive dates");
 Check(SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,10,24))=="Classic"&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,10,25))=="Halloween"&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,10,31))=="Halloween"&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,11,1))=="Classic","Halloween inclusive dates");
 Check(SeasonalRules.TetDate(2027)==new DateTime(2027,2,6)&&SeasonalRules.TetDate(2030)==new DateTime(2030,2,2),"Vietnamese Tet dates include UTC+7 difference in 2030");
 for(int year313=2025;year313<=2045;year313++){var tet313=SeasonalRules.TetDate(year313).Value;Check(SeasonalRules.Resolve("Auto",0,0,tet313.AddDays(-8))==(year313>=2027?"Wizard":"Classic")&&SeasonalRules.Resolve("Auto",0,0,tet313.AddDays(-7))=="Tet"&&SeasonalRules.Resolve("Auto",0,0,tet313.AddDays(7))=="Tet"&&SeasonalRules.Resolve("Auto",0,0,tet313.AddDays(8))=="Classic","Tet boundaries "+year313);}
 Check(SeasonalRules.TetDate(2024)==null&&SeasonalRules.TetDate(2046)==null&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2046,2,1))=="Classic","out-of-table Tet fallback");
 Check(SeasonalRules.Resolve("Auto",12,25,new DateTime(2026,12,25))=="Birthday"&&SeasonalRules.Resolve("Auto",2,6,new DateTime(2027,2,6))=="Birthday","birthday overrides holidays");
 Check(SeasonalRules.Resolve("Auto",2,29,new DateTime(2027,2,28))=="Birthday"&&SeasonalRules.Resolve("Auto",2,29,new DateTime(2028,2,28))!="Birthday"&&SeasonalRules.Resolve("Auto",2,29,new DateTime(2028,2,29))=="Birthday","leap birthday policy");
 foreach(var mode313 in SeasonalRules.Modes.Where(x=>x!="Auto"))Check(SeasonalRules.Resolve(mode313,12,25,new DateTime(2026,12,25))==mode313,"manual override "+mode313);
 var season313=new State{SeasonMode="bad",SeasonIntensity=null,BirthdayMonth=4,BirthdayDay=31,Skin="Mint",PetAccessory="Halo"};SeasonalRules.Normalize(season313);Check(season313.SeasonMode=="Auto"&&season313.SeasonIntensity=="Festive"&&season313.BirthdayMonth==0&&season313.BirthdayDay==0&&season313.Skin=="Mint"&&season313.PetAccessory=="Halo","invalid settings normalized without touching cosmetics");
 using(var stream313=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[]}"))){var legacy313=(State)new DataContractJsonSerializer(typeof(State)).ReadObject(stream313);legacy313.Normalize(now);Check(legacy313.SeasonMode=="Auto"&&legacy313.SeasonIntensity=="Festive"&&legacy313.SeasonParticles&&legacy313.BirthdayMonth==0,"legacy state seasonal migration");}
 season313.SeasonMode="Halloween";season313.SeasonIntensity="Subtle";season313.SeasonParticles=false;season313.BirthdayMonth=2;season313.BirthdayDay=29;using(var stream313=new MemoryStream()){ser.WriteObject(stream313,season313);stream313.Position=0;var restored313=(State)ser.ReadObject(stream313);restored313.Normalize(now);Check(restored313.SeasonMode=="Halloween"&&restored313.SeasonIntensity=="Subtle"&&!restored313.SeasonParticles&&restored313.BirthdayMonth==2&&restored313.BirthdayDay==29,"seasonal preferences JSON roundtrip");}
 Check(SeasonalRules.ParticlesActive(true,true,"Happy")&&!SeasonalRules.ParticlesActive(true,false,"Happy")&&!SeasonalRules.ParticlesActive(false,true,"Happy")&&!SeasonalRules.ParticlesActive(true,true,"Rush")&&!SeasonalRules.ParticlesActive(true,true,"Reminder"),"particles only during eligible motion and mood");
 { // V3.1 final: weekday schedules, daily greeting and menu geometry.
 var monday31=new DateTime(2026,12,7,9,0,0);var friday31=monday31.AddDays(4);
 var m31=new Mission{Due=monday31,Repeat=WeekdaySchedule.MWF,RepeatEvery=9};m31.Normalize();Check(m31.RepeatEvery==1&&Rules.NextDue(m31,monday31)==monday31.AddDays(2),"MWF task next Wednesday");m31.Due=friday31;Check(Rules.NextDue(m31,friday31)==monday31.AddDays(7),"MWF Friday to Monday");
 m31.Repeat=WeekdaySchedule.TT;m31.Due=monday31.AddDays(3);Check(Rules.NextDue(m31,m31.Due.Value)==monday31.AddDays(8),"TT Thursday to Tuesday");Check(Rules.NextDue(m31,monday31.AddDays(8).AddHours(2))==monday31.AddDays(10),"TT late completion skips missed dates");
 var personal31=new Mission{Title="Check",PersonalReminder=monday31,PersonalRepeat=WeekdaySchedule.MWF};var st31=new State{SmartModule=false,Next=monday31.AddDays(30)};st31.Tasks.Add(personal31);Check(Modular.PersonalAt(personal31,monday31.AddHours(-1))==monday31,"first scheduled reminder");Check(Rules.NextAlert(st31,monday31.AddHours(-1))==monday31,"recurring reminder integrated with scheduler");ReleaseRules.AcknowledgeDisplayed(st31,monday31.AddMinutes(5),personal31.Id);Check(Modular.PersonalAt(personal31,monday31.AddHours(1))==monday31.AddDays(2),"acknowledgement rearms on next selected weekday");Check(Modular.PersonalAt(personal31,monday31.AddDays(2).AddHours(3))==monday31.AddDays(2),"same-day late reminder remains eligible");Check(Modular.PersonalAt(personal31,monday31.AddDays(3))==friday31,"missed weekday not delivered on off-day");Check(Modular.PersonalAt(personal31,monday31.AddDays(5))==monday31.AddDays(7),"no weekend scheduled reminder");personal31.Done=true;Check(Modular.PersonalAt(personal31,friday31)==DateTime.MaxValue,"completed task stops scheduled reminders");personal31.Done=false;personal31.Due=monday31.AddDays(1);var start31=personal31.PersonalReminder;Modular.Reschedule(personal31,friday31);Check(personal31.PersonalReminder==start31&&personal31.PersonalAlerted==monday31.AddMinutes(5),"deadline reschedule preserves independent reminder");
 personal31.Repeat=WeekdaySchedule.MWF;personal31.Due=friday31;var successor31=Rules.Complete(st31,personal31,friday31);Check(successor31!=null&&successor31.Due==monday31.AddDays(7)&&successor31.PersonalRepeat==WeekdaySchedule.MWF&&Modular.PersonalAt(successor31,friday31)==monday31.AddDays(7),"successor inherits independent weekday schedule without replay");
 var tt31=new Mission{PersonalReminder=monday31,PersonalRepeat=WeekdaySchedule.TT};Check(Modular.PersonalAt(tt31,monday31)==monday31.AddDays(1),"start on nonselected day rolls forward");Check(Modular.PersonalAt(tt31,monday31.AddDays(4))==monday31.AddDays(8),"TT Friday defers to Tuesday");
 Check(GreetingRules.Due(st31,monday31)&&GreetingRules.CanGreet(st31,monday31,false)&&!GreetingRules.CanGreet(st31,monday31,true),"greeting blocked by priority");st31.LastGreeting=monday31.Date;Check(!GreetingRules.Due(st31,monday31.AddHours(8))&&GreetingRules.Due(st31,monday31.AddDays(1)),"daily greeting dedupe");st31.GreetingName="Alex";Check(GreetingRules.Text(st31,monday31,0,true).StartsWith("Good morning, Alex!")&&GreetingRules.Text(st31,new DateTime(2026,12,25,18,0,0),0,false).Contains("Merry Christmas!"),"personalized and seasonal greeting");st31.Language="vi";Check(GreetingRules.Text(st31,monday31,0,false).StartsWith("Chào buổi sáng"),"Vietnamese greeting");
 using(var stream31=new MemoryStream()){ser.WriteObject(stream31,st31);stream31.Position=0;var back31=(State)ser.ReadObject(stream31);back31.Normalize(monday31);Check(back31.LastGreeting==monday31.Date&&back31.GreetingName=="Alex"&&back31.Tasks.Any(x=>x.PersonalRepeat==WeekdaySchedule.MWF),"weekday and greeting JSON roundtrip");}
 using(var legacyStream31=new MemoryStream(Encoding.UTF8.GetBytes("{\"Tasks\":[{\"Title\":\"Legacy\"}]}"))){var legacy31=(State)ser.ReadObject(legacyStream31);legacy31.Normalize(monday31);Check(legacy31.RadialMenu&&legacy31.GreetingEnabled&&legacy31.GreetingSummary&&legacy31.Tasks[0].PersonalRepeat==WeekdaySchedule.Once,"legacy data defaults");}
 Check(QuickMenuLayout.Create(0,0,120,120,60,60)==null,"small screen fallback");
 foreach(double robotSize311 in new[]{76.8,128.0,204.8})foreach(double screenX311 in new[]{-1920.0,0.0})foreach(double centerX311 in new[]{screenX311+robotSize311/2,screenX311+960,screenX311+1920-robotSize311/2})foreach(double centerY311 in new[]{robotSize311/2,500.0,1000-robotSize311/2}){
  var menuPlan311=QuickMenuLayout.Create(screenX311,0,1920,1000,centerX311,centerY311,robotSize311,robotSize311);
  Check(menuPlan311!=null,"radial layout available on desktop");
  Check(Math.Abs(menuPlan311.Left+menuPlan311.Hub.X-centerX311)<.0001&&Math.Abs(menuPlan311.Top+menuPlan311.Hub.Y-centerY311)<.0001,"menu anchor is actual robot");
  Check(menuPlan311.Left>=screenX311&&menuPlan311.Top>=0&&menuPlan311.Left+menuPlan311.Width<=screenX311+1920&&menuPlan311.Top+menuPlan311.Height<=1000,"radial window bounds");
  foreach(var menuButton311 in menuPlan311.Buttons){Check(menuButton311.X>=QuickMenuLayout.ButtonWidth/2&&menuButton311.X<=menuPlan311.Width-QuickMenuLayout.ButtonWidth/2&&menuButton311.Y>=QuickMenuLayout.ButtonHeight/2&&menuButton311.Y<=menuPlan311.Height-QuickMenuLayout.ButtonHeight/2,"radial button bounds");Check(Math.Abs(menuButton311.X-menuPlan311.Hub.X)>=(robotSize311+QuickMenuLayout.ButtonWidth)/2+QuickMenuLayout.Gap-.0001||Math.Abs(menuButton311.Y-menuPlan311.Hub.Y)>=(robotSize311+QuickMenuLayout.ButtonHeight)/2+QuickMenuLayout.Gap-.0001,"menu never covers robot");}
  for(int menuI311=0;menuI311<8;menuI311++)for(int menuJ311=menuI311+1;menuJ311<8;menuJ311++)Check(Math.Abs(menuPlan311.Buttons[menuI311].X-menuPlan311.Buttons[menuJ311].X)>=QuickMenuLayout.ButtonWidth+QuickMenuLayout.Gap-.0001||Math.Abs(menuPlan311.Buttons[menuI311].Y-menuPlan311.Buttons[menuJ311].Y)>=QuickMenuLayout.ButtonHeight+QuickMenuLayout.Gap-.0001,"radial button gap");
 }
 var focusState311=new State{WorkMinutes=1,ShortBreakMinutes=1,WorkSeconds=120,WorkSessions=2,WorkTargetId="saved-task"};var focusClock311=new WorkClock();var focusDate311=new DateTime(2026,12,1,10,0,0);
 Check(WorkRules.TimerText(1500)=="25:00"&&WorkRules.TimerText(3601)=="01:00:01"&&WorkRules.TimerText(0)=="00:00","compact focus timer formatting");
 Check(focusClock311.Start(focusState311,"Focus",null,focusDate311)&&focusClock311.Tick(focusState311,focusDate311.AddMinutes(1))=="Focus","unlinked focus completes");
 Check(WorkRules.TodaySeconds(focusState311,focusDate311)==60&&WorkRules.TodaySessions(focusState311,focusDate311)==1&&focusState311.WorkSeconds==180&&focusState311.WorkSessions==3,"daily and lifetime focus totals");
 Check(focusClock311.Start(focusState311,"Short break",null,focusDate311.AddMinutes(2))&&focusClock311.Tick(focusState311,focusDate311.AddMinutes(3))=="Short break"&&WorkRules.TodaySeconds(focusState311,focusDate311)==60,"break does not count as focus");
 Check(WorkRules.TodaySeconds(focusState311,focusDate311.AddDays(1))==0&&WorkRules.TodaySessions(focusState311,focusDate311.AddDays(1))==0,"daily read resets at midnight");
 using(var focusStream311=new MemoryStream()){ser.WriteObject(focusStream311,focusState311);focusStream311.Position=0;var focusRestored311=(State)ser.ReadObject(focusStream311);Check(focusRestored311.WorkTargetId=="saved-task"&&WorkRules.TodaySeconds(focusRestored311,focusDate311)==60&&WorkRules.TodaySessions(focusRestored311,focusDate311)==1,"focus selection and daily totals persist");}
 Check(focusClock311.Start(focusState311,"Focus",null,focusDate311.AddDays(1))&&focusClock311.Tick(focusState311,focusDate311.AddDays(1).AddMinutes(1))=="Focus"&&WorkRules.TodaySeconds(focusState311,focusDate311.AddDays(1))==60&&WorkRules.TodaySessions(focusState311,focusDate311.AddDays(1))==1&&focusState311.WorkSeconds==240,"next day starts fresh without losing lifetime");
 Check(SeasonalRules.Resolve("Auto",12,1,new DateTime(2026,12,1))=="Birthday"&&SeasonalRules.Resolve("Classic",0,0,new DateTime(2026,12,1))=="Classic"&&GreetingRules.Text(new State(),new DateTime(2026,12,1,8,0,0),0,false).Contains("Merry Christmas!"),"December 1 greeting and manual override");
 }
 Console.WriteLine(tests+" tests passed.");}
}

