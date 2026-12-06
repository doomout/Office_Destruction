$ErrorActionPreference = 'Stop'
$source = "using System;`nusing System.Collections.Generic;`n"
foreach ($name in @('Scripts/World/OfficeLayout.cs','Scripts/World/OfficeNavigation.cs','Scripts/Enemies/OfficeDefenseRules.cs','Scripts/Combat/OfficeCombatRules.cs')) {
    $source += (Get-Content "$PSScriptRoot/../Assets/Office_Destruction/$name" -Raw -Encoding UTF8) -replace '(?m)^using [^;]+;\s*', ''
}
$source += @'
namespace Office_Destruction {
public static class ExpansionChecks {
static void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
public static string Run() {
var counts = new Dictionary<string,int>();
for(int room=1; room<=4; room++) for(int i=0;i<OfficeDefenseRules.Count(room);i++) {
string name=OfficeDefenseRules.Name(room,i); if(!counts.ContainsKey(name)) counts[name]=0; counts[name]++;
}
string[] names={"경비","사원","주임","대리","차장","부장","이사","상무","전무"};
int[] expected={10,10,7,5,3,2,1,1,1};
for(int i=0;i<names.Length;i++) Check(counts[names[i]]==expected[i], "Roster: "+names[i]);
Check(counts.Count==9,"Unexpected rank");
int layouts=0,spawns=0;
for(int style=0;style<5;style++) for(int seed=0;seed<30;seed++) {
var plan=OfficeLayout.Create(style,seed); Check(plan.walls.Count==0,"Interior walls remain");
var nav=new OfficeNavigation(plan); var points=nav.SpawnPoints(22,new Random(seed));
Check(points.Count==22,"Missing NPCs");
for(int i=0;i<points.Count;i++) {
var p=points[i]; var footprint=new OfficeLayout.Area(p.x,p.z,.92f,.92f);
foreach(var prop in plan.furniture) Check(!footprint.Overlaps(prop.Footprint),"Spawn in prop");
for(int j=0;j<i;j++) Check(Math.Pow(p.x-points[j].x,2)+Math.Pow(p.z-points[j].z,2)>=4,"Overlapping NPCs");
} layouts++;spawns+=points.Count;
}
Check(!OfficeCombatRules.Rage(251,500)&&OfficeCombatRules.Rage(250,500),"Rage threshold");
Check(!OfficeCombatRules.Gift(11,1000)&&OfficeCombatRules.Gift(10,1000),"Gift threshold");
Check(OfficeCombatRules.DamageResult(1000,9999,1000,false)==10,"Phase one can be skipped");
Check(OfficeCombatRules.DamageResult(100,9999,500,true)==0,"Phase two cannot die");
Check(OfficeDefenseRules.BossHealth==1000 && OfficeCombatRules.PhaseTwoHealth(10,1000)==3000 && OfficeCombatRules.PhaseTwoHealth(1,1000)==3000,"Wrong robot health");
Check(OfficeCombatRules.Weapons.Length==8,"Weapon slots");
Check(OfficeCombatRules.Cooldowns[3]<OfficeCombatRules.Cooldowns[2],"Machinegun speed");
Check(OfficeCombatRules.Ranges[6]>OfficeCombatRules.Ranges[5],"Rocket range");
return "PASS: exact rank roster; "+layouts+" open layouts / "+spawns+" safe NPC spawns; boss thresholds, lethal-hit clamp, recovery and weapon rules.";
}}}
'@
Add-Type -TypeDefinition $source -Language CSharp
[Office_Destruction.ExpansionChecks]::Run()
