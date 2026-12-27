using Steppe;

int passed = 0;
void Check(bool ok, string name)
{
    if (!ok) throw new Exception(name);
    Console.WriteLine("PASS  " + name);
    passed++;
}

var roster = FighterStats.Defaults();
var rules = new CombatRules();
BattleManager Duel()
{
    var duel = new BattleManager(roster[0],roster[1],rules);
    for(int i=0; i<150; i++) duel.Tick(default,default);
    duel.A.X=550;
    duel.B.X=680;
    return duel;
}
var hp = new HealthSystem(100);
Check(hp.Lose(120)==100 && hp.Current==0 && hp.Lose(-10)==0,"health bounds");
var energy = new EnergySystem(100);
energy.Gain(120);
Check(energy.Spend(30) && !energy.Spend(71) && energy.Current==70,"energy");
Check(DamageSystem.Calculate(15,8,.8f)==3,"reduction");
Check(roster.All(f=>f.Valid),"roster");
var duel = Duel();
var jab = new Command { Attack = Move.Light };
duel.Tick(jab,default);
for(int i=0;i<4;i++) duel.Tick(default,default);
Check(duel.B.Health.Current==90,"startup");
for(int i=0;i<15;i++) duel.Tick(default,default);
Check(duel.B.Health.Current==82,"single contact");
Check(duel.A.UltimateHits==1 && duel.B.UltimateHits==0,"one charge per attack, attacker only");
duel.B.Health.Lose(90);
for(int n=0;n<140;n++) duel.Tick(default,default);
Check(duel.A.UltimateHits==1 && duel.Round.Number==2,"charge carries to next round");
duel = Duel();
duel.A.Health.Lose(99);
duel.B.Health.Lose(89);
duel.Tick(jab,jab);
for(int i=0;i<10;i++) duel.Tick(default,default);
Check(duel.Round.Winner==0 && duel.A.Health.Current==0 && duel.B.Health.Current==0,"simultaneous KO");
duel = Duel();
for(int i=0;i<3600;i++) duel.Tick(default,default);
Check(duel.Round.State==Phase.Finish && duel.Round.Winner==0 && duel.Round.Number==1,"time draw");
duel = Duel();
for(int i=0;i<2;i++){
    duel.B.Health.Lose(100);
    for(int n=0;n<290;n++) duel.Tick(default,default);
}
Check(duel.Round.State==Phase.Result && duel.Round.LeftWins==2,"best of three");
var bot = new EnemyAI(Difficulty.Normal,37);
duel = Duel();
for(int i=0;i<3500 && duel.Round.State==Phase.Fighting;i++) duel.Tick(default,bot.Decide(duel.B,duel.A));
Check(duel.A.Health.Current==0,"AI finishes idle opponent");
var guard=new Command {Guard=true};
duel=Duel();
duel.Tick(jab,guard);
for(int n=0;n<5;n++) duel.Tick(default,guard);
Check(duel.B.Health.Current==90 && duel.B.Counter>0 && duel.A.Stun>0,"perfect block at frame six");
Check(duel.A.UltimateHits==0,"parried attack gives no charge");
duel=Duel();
duel.Tick(default,guard);
duel.Tick(jab,guard);
for(int n=0;n<5;n++) duel.Tick(default,guard);
Check(duel.B.Health.Current==88 && duel.B.Counter==0,"normal block at frame seven");
Check(duel.A.UltimateHits==0,"chip damage gives no charge");
duel=Duel();
duel.Tick(new Command{Dash=true,Attack=Move.Light},default);
for(int n=0;n<16;n++) duel.Tick(default,default);
Check(duel.A.Combo.Name==Technique.DashStrike && duel.A.Energy.Current<30,"dash strike");
duel=Duel();
duel.Tick(jab,default);
duel.Tick(jab,default);
duel.Tick(jab,default);
for(int n=0;n<52;n++) duel.Tick(default,default);
Check(duel.A.Combo.Hits==3 && duel.A.Combo.Total==26 && duel.A.Combo.Name==Technique.TripleSlash,"buffered triple slash");
var c=new ComboSystem();
c.Land(Move.Heavy,15,Technique.None);
c.Land(Move.Light,8,Technique.None);
Check(c.Detect(Move.Heavy,false,false,false)==Technique.PowerCombo,"power combo");
for(int i=0;i<62;i++) c.Tick();
Check(c.Hits==0 && c.Total==0,"combo expiry");
duel=Duel();
duel.A.X=180;
duel.Tick(jab,default);
for(int n=0;n<90;n++) duel.Tick(default,default);
Check(duel.A.UltimateHits==0,"whiff gives no charge");
duel.A.Energy.Gain(100);
var ult=new Command{Attack=Move.Ultimate};
duel.Tick(ult,default);
Check(duel.A.Action==Move.None,"ordinary energy cannot pay for ultimate");
for(int hit=1;hit<=11;hit++)
{
    duel.B.Health.Heal(90);
    duel.A.X=540; duel.B.X=680;
    duel.Tick(jab,default);
    for(int tick=0;tick<75;tick++) duel.Tick(default,default);
    Check(duel.A.Combo.Hits==0 && duel.A.UltimateHits==Math.Min(10,hit),"independent charge "+hit);
    if(hit==9)
    {
        duel.Tick(ult,default);
        Check(duel.A.Action==Move.None,"nine hits not ready");
    }
    if(hit==10) Check(duel.A.UltimateReady,"exactly ten hits ready");
}
duel.A.Energy.Spend(100);
duel.Tick(ult,default);
Check(duel.A.Energy.Current<1 && duel.A.Casting && duel.A.UltimateHits==0,"ultimate independent of empty energy");
for(int tick=0;tick<80;tick++) duel.Tick(default,default);
Check(duel.A.UltimateHits==0 && duel.B.Health.Current==42,"one ultimate hit and no self-charge");
duel.Tick(ult,default);
Check(!duel.A.Casting,"cannot repeat spent ultimate");
duel=Duel();
var brain=new EnemyAI(Difficulty.Boss,42);
duel.B.Stun=5;
brain.Decide(duel.B,duel.A);
Check(brain.State==AIState.Stunned,"AI stun");
duel.B.Health.Lose(90);
brain.Decide(duel.B,duel.A);
Check(brain.State==AIState.Dead,"AI death");
duel=Duel();
duel.Training=true;
for(int i=0;i<4000;i++) duel.Tick(i%24==0 ? jab : default,default);
Check(duel.Round.State==Phase.Fighting && duel.Round.Remaining==3600 && duel.A.Energy.Current==100,"training");
var run=new GameState { Mode=Mode.Survival, Right=5, Arena=4 };
run.NextWave(45);
Check(run.Wave==1 && run.HealthCarry==57 && run.Arena==0 && run.Right==0,"survival carry");
foreach(var hero in roster){
    var m=new BattleManager(hero,roster[0],rules);
    m.Round.State=Phase.Fighting;
    m.A.X=520; m.B.X=680;
    m.Tick(new Command{Attack=Move.Special},default);
    for(int n=0;n<25;n++) m.Tick(default,default);
    Check(m.B.Health.Current<100 && m.A.Combo.Hits==1,hero.id+" special");
}
for(int i=0;i<4;i++){
    var ai1=new EnemyAI((Difficulty)i,31);
    var ai2=new EnemyAI(Difficulty.Normal,74);
    var m=new BattleManager(roster[i],roster[i+1],rules);
    int turns=0;
    for(;turns<24000 && m.Round.State!=Phase.Result;turns++){
        if(m.Round.State!=Phase.Fighting || m.Stop>0) m.Tick(default,default);
        else m.Tick(ai1.Decide(m.A,m.B,rules),ai2.Decide(m.B,m.A,rules));
        if(m.B.X-m.A.X<85.99f || m.A.X<65 || m.B.X>1215) throw new Exception("arena bounds");
    }
    Check(m.Round.State==Phase.Result,"full simulated match "+i);
}
duel=Duel();
duel.B.Health.Lose(90);
duel.Tick(default,default);
Check(duel.Round.Number==1,"winning hit keeps round number");
for(int i=0;i<130;i++) duel.Tick(default,default);
Check(duel.Round.Number==2 && duel.Round.State==Phase.Countdown,"next round number");
duel=Duel();
duel.StartTraining();
duel.Tick(new Command{Attack=Move.Ultimate},default);
Check(duel.A.Energy.Current==100 && !duel.A.Casting,"training starts with only regular energy full");
var heavy=new Command{Attack=Move.Heavy};
foreach (var (moves,expected) in new[]{
    (new[]{jab,jab,heavy},Technique.SwordFinisher),
    (new[]{heavy,jab,heavy},Technique.PowerCombo),
    (new[]{jab,heavy,new Command{Attack=Move.Special}},Technique.SteppeStorm),
    (new[]{new Command{Jump=true,Attack=Move.Light}},Technique.AirAttack),
    (new[]{new Command{Crouch=true,Attack=Move.Heavy}},Technique.LowKick),
    (new[]{new Command{Attack=Move.Special},jab},Technique.SpecialCombo)})
{
    duel=Duel();
    for(int i=0;i<90 && duel.MaxCombo<moves.Length;i++) duel.Tick(i<moves.Length ? moves[i] : default,default);
    Check(duel.MaxCombo==moves.Length && duel.A.Combo.Name==expected,"live "+expected);
}
duel=Duel();
duel.Tick(jab,guard);
for(int i=0;i<5;i++) duel.Tick(default,guard);
while(duel.Stop>0) duel.Tick(default,default);
duel.Tick(default,heavy);
for(int i=0;i<5;i++) duel.Tick(default,default);
Check(duel.B.Combo.Name==Technique.Counter,"parry to counter");
Check(duel.B.UltimateHits==1 && duel.A.UltimateHits==0,"P2 gains charge independently");
foreach(var hero in roster)
{
    var m=new BattleManager(hero,roster[0],rules);
    m.Round.State=Phase.Fighting;
    m.A=new FighterController(hero,1,rules,10);
    m.A.X=510; m.B.X=710;
    m.Tick(ult,default);
    for(int n=0;n<45 && !m.A.Connected;n++) m.Tick(default,default);
    bool distinct=hero.id switch
    {
        "Temur"=>m.A.Invincible>50,
        "Boroo"=>m.A.Energy.Current==100 && m.A.Strike.recovery<10,
        "Khangai"=>m.B.Stun>60,
        "Suld"=>m.B.Push<0 && m.B.Vy>0,
        "Gal"=>m.B.Vy>10 && m.A.Strike.recovery<10,
        "Tsas"=>m.B.Frozen>0,
        "KharSuld"=>m.B.Energy.Current<=4,
        _=>false
    };
    Check(m.A.Connected && distinct && m.A.UltimateHits==0,hero.id+" ultimate impact");
}
duel=Duel();
duel.A.Energy.Gain(100);
var hard=new EnemyAI(Difficulty.Hard,6);
bool early=false,ready=false;
for(int n=0;n<200;n++) early|=hard.Decide(duel.A,duel.B,rules).Attack==Move.Ultimate;
duel.A=new FighterController(roster[0],1,rules,10);
duel.A.X=530;
for(int n=0;n<200;n++) ready|=hard.Decide(duel.A,duel.B,rules).Attack==Move.Ultimate;
Check(!early && ready,"AI respects charge");
run.NextWave(30); run.NextWave(20);
Check(run.Level==Difficulty.Hard,"survival escalation");
run.RestartSurvival();
Check(run.HealthCarry==0 && run.Wave==0 && run.Level==Difficulty.Normal && run.Arena==4 && run.Right==5,"survival restart");
var boss=new FighterController(roster[6],-1,rules);
foreach(int phase in new[]{1,2,3})
{
    brain.Decide(boss,duel.A);
    Check(brain.Stage==phase,"boss phase "+phase);
    boss.Health.Lose(60);
}

var bindings=Enumerable.Range(1,20).ToArray();
var profile=PlayerProgress.Create(bindings);
bool Allowed(int key)=>key>0 && key<40;
Check(profile.Valid && profile.level==1 && profile.characters==3,"new profile");
Check(!profile.CanChoose(Mode.Duel,4) && profile.CanChoose(Mode.Training,4) &&
    profile.CanChoose(Mode.Local,4),"free practice and local roster");
Check(profile.settings.Rebind(1,14,Allowed) && profile.settings.bindings[13]==2 &&
    profile.settings.ValidBindings(Allowed) && !profile.settings.Rebind(0,-1,Allowed),"key conflict swap and rejection");
run=new GameState();
Check(!StoryManager.Prepare(profile,run,1) && !StoryManager.Open(profile,-1),"locked chapters");
Check(ShopManager.Wear(profile,Slot.Weapon,1)==Purchase.Insufficient &&
    ShopManager.Recruit(profile,2)==Purchase.Insufficient && profile.coins==0,"insufficient funds");
BattleManager Finish(bool win)
{
    var m=Duel();
    for(int i=0;i<2;i++){
        (win ? m.B : m.A).Health.Lose(200);
        for(int j=0;j<290;j++) m.Tick(default,default);
    }
    return m;
}
var victory=Finish(true);
var defeat=Finish(false);
Check(RewardSystem.Complete(profile,run,Duel()).Gold==0 && !run.Rewarded,"no early payout");
RewardSystem.Complete(profile,run,defeat);
Check(profile.losses==1 && profile.coins==0 && profile.experience==10,"loss stats without coins");
for (int i=0;i<StoryManager.Count;i++)
{
    Check(StoryManager.Prepare(profile,run,i) && run.Left==0 && run.Arena==i &&
        Enumerable.Range(0,5).All(j=>StoryManager.Chapters[i].Line(true,j).Length>0 &&
            StoryManager.Chapters[i].Line(false,j).Length>0),"bilingual chapter "+(i+1));
    run.BeginMatch();
    var result=RewardSystem.Complete(profile,run,victory);
    Check(profile.chapters==i+1 && profile.level==i+2 && result.FirstClear && result.Gold>=70,"chapter clear "+(i+1));
    int total=profile.coins;
    RewardSystem.Complete(profile,run,victory);
    Check(total==profile.coins && profile.wins==i+1,"no duplicate payout "+(i+1));
}
Check(profile.characters==63 && profile.bossWins==1 && profile.achievements.HasFlag(Achievement.EternalSky|Achievement.SixWarriors|Achievement.BossSlayer),"boss ending and recruits");
StoryManager.Prepare(profile,run,0);
run.BeginMatch();
Check(RewardSystem.Complete(profile,run,victory).Gold==30 && profile.chapters==5,"replay without first clear bonus");
int wallet=profile.coins;
Check(ShopManager.Wear(profile,Slot.Weapon,1)==Purchase.Purchased && ShopManager.Wear(profile,Slot.Armor,4)==Purchase.Purchased &&
    profile.weapon==1 && profile.armor==4 && profile.coins==wallet-150,"purchase both slots");
Check(ShopManager.Wear(profile,Slot.Armor,1)==Purchase.Unavailable && ShopManager.Wear(profile,Slot.Armor,0)==Purchase.Equipped &&
    ShopManager.Wear(profile,Slot.Armor,4)==Purchase.Equipped && profile.coins==wallet-150,"equip and unequip for free");
var buyer=PlayerProgress.Create(bindings);
buyer.coins=125;
Check(ShopManager.Recruit(buyer,2)==Purchase.Purchased && buyer.Unlocked(2) &&
    ShopManager.Recruit(buyer,2)==Purchase.Unavailable && buyer.coins==5,"single recruitment charge");
RewardSystem.Complete(buyer,new GameState{Mode=Mode.Training},victory);
RewardSystem.Complete(buyer,new GameState{Mode=Mode.Local},victory);
Check(buyer.wins==0 && buyer.localMatches==1 && buyer.coins==5,"local and training do not farm currency");
victory.MaxCombo=4; victory.Parries=2; victory.TotalDamage=190;
RewardSystem.Complete(buyer,new GameState{Mode=Mode.Survival,Wave=2},victory);
Check(buyer.bestWave==3 && buyer.damage==190 && buyer.achievements.HasFlag(Achievement.PerfectGuard|
    Achievement.Survivor|Achievement.ThreeHits|Achievement.FirstVictory),"combat achievements");

var options=new System.Text.Json.JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
string Encode(PlayerProgress p)=>System.Text.Json.JsonSerializer.Serialize(p,options);
PlayerProgress Decode(string s)
{
    try { return System.Text.Json.JsonSerializer.Deserialize<PlayerProgress>(s,options); }
    catch (System.Text.Json.JsonException ex) { throw new FormatException("bad JSON",ex); }
}
string dir=Path.Combine(Path.GetTempPath(),"SteppeCheck-"+Guid.NewGuid().ToString("N"));
string path=Path.Combine(dir,"progress.json");
var saves=new SaveManager(dir,Encode,Decode);
try
{
    Check(saves.Load(bindings).Valid && File.Exists(path) && File.Exists(path+".bak"),"create default and backup");
    profile.settings.mongolian=false;
    profile.settings.music=2;
    profile.settings.flash=false;
    Check(saves.Save(profile) && Encode(saves.Load(bindings))==Encode(profile),"all fields survive JSON round trip");
    Check(saves.Save(buyer) && Decode(File.ReadAllText(path+".bak")).chapters==5,"rotate previous save");
    File.WriteAllText(path,"{truncated");
    Check(saves.Load(bindings).chapters==5 && saves.Recovered && Decode(File.ReadAllText(path)).Valid,"restore backup and repair");
    File.WriteAllText(path,"{}"); File.WriteAllText(path+".bak","null");
    Check(saves.Load(bindings).level==1 && saves.NewAfterCorruption && !saves.Recovered &&
        Decode(File.ReadAllText(path+".bak")).Valid,"recover two invalid files");
    File.WriteAllText(path,"{\"version\":999}");
    saves.Load(bindings);
    Check(saves.ReadOnly && !saves.Save(profile) && File.ReadAllText(path)=="{\"version\":999}","preserve future save");
}
finally
{
    if (Directory.Exists(dir)) Directory.Delete(dir,true);
}
Console.WriteLine($"{passed} passed");
