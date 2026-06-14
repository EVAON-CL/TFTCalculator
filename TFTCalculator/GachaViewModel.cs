using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TFTCalculator
{
    // ---------------- 基础数据定义 ----------------
    public class HeroBase
    {
        public string Name { get; set; }
        public double HP { get; set; }
        public double InitialMana { get; set; }
        public double MaxMana { get; set; }
        public double AD { get; set; }
        public double AP { get; set; } // 新增基础法强，通常为100
        public double Armor { get; set; }
        public double MR { get; set; }
        public double AS { get; set; }
        public double Range { get; set; }
        public double CritRate { get; set; }
        public double SkillBaseDmg { get; set; } // 技能基础伤害
        public bool IsMagicSkill { get; set; }   // 技能是魔法伤害还是物理伤害
    }

    public class ItemBase
    {
        public string Name { get; set; }
        public double BonusHP { get; set; }
        public double BonusAD { get; set; }
        public double BonusAP { get; set; } // 新增法强加成
        public double BonusArmor { get; set; }
        public double BonusMR { get; set; }
        public double BonusAS { get; set; }
    }

    public class TraitBase
    {
        public string Name { get; set; }
        public double BonusHP { get; set; }
        public double BonusAD { get; set; }
        public double BonusArmor { get; set; }
        public double BonusAP { get; set; } // 新增法强加成
    }

    // ---------------- 页面数据上下文 (Calculator ViewModel) ----------------
    public class CalculatorViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<HeroRowViewModel> Rows { get; set; }

        public static Dictionary<string, HeroBase> HeroDict { get; set; }
        public static Dictionary<string, ItemBase> ItemDict { get; set; }
        public static Dictionary<string, TraitBase> TraitDict { get; set; }

        public List<string> AvailableHeroes => HeroDict.Keys.ToList();
        public List<string> AvailableItems => ItemDict.Keys.ToList();
        public List<string> AvailableTraits => TraitDict.Keys.ToList();
        public List<int> AvailableStars => new List<int> { 1, 2, 3 };

        public ICommand AddRowCommand { get; }
        public ICommand RemoveRowCommand { get; }

        public CalculatorViewModel()
        {
            InitializeDatabases();
            Rows = new ObservableCollection<HeroRowViewModel>();
            Rows.CollectionChanged += (s, e) => UpdateTotals(); // 监听行集合变化

            AddRowCommand = new RelayCommand(_ => AddNewRow());
            RemoveRowCommand = new RelayCommand(param =>
            {
                if (param is HeroRowViewModel row)
                {
                    row.PropertyChanged -= Row_PropertyChanged;
                    Rows.Remove(row);
                }
            });

            AddNewRow(); // 默认添加一行
        }

        private void InitializeDatabases()
        {
            // 模拟数据扩充，增加技能伤害和伤害类型
            HeroDict = new Dictionary<string, HeroBase>
            {
                { "凯特琳", new HeroBase { Name="凯特琳", HP=500, InitialMana=0, MaxMana=90, AD=50, AP=100, Armor=20, MR=20, AS=0.75, Range=4, CritRate=0.25, SkillBaseDmg=515, IsMagicSkill=false } },
                { "阿狸", new HeroBase { Name="阿狸", HP=650, InitialMana=20, MaxMana=60, AD=40, AP=100, Armor=25, MR=25, AS=0.70, Range=3, CritRate=0.25, SkillBaseDmg=450, IsMagicSkill=true } },
                { "盖伦", new HeroBase { Name="盖伦", HP=800, InitialMana=0, MaxMana=80, AD=60, AP=100, Armor=45, MR=40, AS=0.60, Range=1, CritRate=0.25, SkillBaseDmg=300, IsMagicSkill=false } }
            };

            ItemDict = new Dictionary<string, ItemBase>
            {
                { "无", new ItemBase { Name="无" } },
                { "暴风之剑", new ItemBase { Name="暴风之剑", BonusAD=10 } },
                { "无用大棒", new ItemBase { Name="无用大棒", BonusAP=10 } },
                { "锁子甲", new ItemBase { Name="锁子甲", BonusArmor=20 } },
                { "巨人腰带", new ItemBase { Name="巨人腰带", BonusHP=150 } },
                { "反曲之弓", new ItemBase { Name="反曲之弓", BonusAS=0.10 } },
                { "负极斗篷", new ItemBase { Name="负极斗篷", BonusMR=20 } }
            };

            TraitDict = new Dictionary<string, TraitBase>
            {
                { "无", new TraitBase { Name="无" } },
                { "艾欧尼亚", new TraitBase { Name="艾欧尼亚", BonusAD=15, BonusAP=15 } },
                { "格斗家", new TraitBase { Name="格斗家", BonusHP=200 } },
                { "法师", new TraitBase { Name="法师", BonusAP=25 } },
                { "护卫", new TraitBase { Name="护卫", BonusArmor=30 } }
            };
        }

        private void AddNewRow()
        {
            var newRow = new HeroRowViewModel(this);
            newRow.PropertyChanged += Row_PropertyChanged; // 监听单行数据变化以更新汇总
            Rows.Add(newRow);
        }

        private void Row_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // 当行内的计算结果改变时，更新汇总
            if (e.PropertyName == nameof(HeroRowViewModel.FinalPhysicalDPS) ||
                e.PropertyName == nameof(HeroRowViewModel.FinalMagicDPS) ||
                e.PropertyName == nameof(HeroRowViewModel.FinalPhysicalEHP) ||
                e.PropertyName == nameof(HeroRowViewModel.FinalMagicEHP))
            {
                UpdateTotals();
            }
        }

        // --- 汇总统计属性 ---
        private double _totalPhysicalDPS;

        public double TotalPhysicalDPS
        { get => _totalPhysicalDPS; set { _totalPhysicalDPS = value; OnPropertyChanged(); } }

        private double _totalMagicDPS;

        public double TotalMagicDPS
        { get => _totalMagicDPS; set { _totalMagicDPS = value; OnPropertyChanged(); } }

        private double _totalPhysicalEHP;

        public double TotalPhysicalEHP
        { get => _totalPhysicalEHP; set { _totalPhysicalEHP = value; OnPropertyChanged(); } }

        private double _totalMagicEHP;

        public double TotalMagicEHP
        { get => _totalMagicEHP; set { _totalMagicEHP = value; OnPropertyChanged(); } }

        private void UpdateTotals()
        {
            TotalPhysicalDPS = Math.Round(Rows.Sum(r => r.FinalPhysicalDPS), 1);
            TotalMagicDPS = Math.Round(Rows.Sum(r => r.FinalMagicDPS), 1);
            TotalPhysicalEHP = Math.Round(Rows.Sum(r => r.FinalPhysicalEHP));
            TotalMagicEHP = Math.Round(Rows.Sum(r => r.FinalMagicEHP));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // ---------------- 单行表格视图模型 (Row ViewModel) ----------------
    public class HeroRowViewModel : INotifyPropertyChanged
    {
        private CalculatorViewModel _parent;

        public HeroRowViewModel(CalculatorViewModel parent)
        {
            _parent = parent;
            _starLevel = 1;
            _selectedItem1 = "无"; _selectedItem2 = "无"; _selectedItem3 = "无";
            _selectedTrait1 = "无"; _selectedTrait2 = "无"; _selectedTrait3 = "无"; _selectedTrait4 = "无"; _selectedTrait5 = "无";
            _dmgTakenPerSec = 0;
        }

        // --- 用户输入项 ---
        private string _selectedHero;

        public string SelectedHero
        { get => _selectedHero; set { _selectedHero = value; Recalculate(); OnPropertyChanged(); } }

        private int _starLevel;

        public int StarLevel
        { get => _starLevel; set { _starLevel = value; Recalculate(); OnPropertyChanged(); } }

        // 模拟受击秒伤（用于计算受击回蓝）
        private double _dmgTakenPerSec;

        public double DmgTakenPerSec
        { get => _dmgTakenPerSec; set { _dmgTakenPerSec = value; Recalculate(); OnPropertyChanged(); } }

        private string _selectedItem1; public string SelectedItem1
        { get => _selectedItem1; set { _selectedItem1 = value; Recalculate(); OnPropertyChanged(); } }

        private string _selectedItem2; public string SelectedItem2
        { get => _selectedItem2; set { _selectedItem2 = value; Recalculate(); OnPropertyChanged(); } }

        private string _selectedItem3; public string SelectedItem3
        { get => _selectedItem3; set { _selectedItem3 = value; Recalculate(); OnPropertyChanged(); } }

        // 5个羁绊槽
        private string _selectedTrait1; public string SelectedTrait1

        { get => _selectedTrait1; set { _selectedTrait1 = value; Recalculate(); OnPropertyChanged(); } }

        private string _selectedTrait2; public string SelectedTrait2
        { get => _selectedTrait2; set { _selectedTrait2 = value; Recalculate(); OnPropertyChanged(); } }

        private string _selectedTrait3; public string SelectedTrait3
        { get => _selectedTrait3; set { _selectedTrait3 = value; Recalculate(); OnPropertyChanged(); } }

        private string _selectedTrait4; public string SelectedTrait4
        { get => _selectedTrait4; set { _selectedTrait4 = value; Recalculate(); OnPropertyChanged(); } }

        private string _selectedTrait5; public string SelectedTrait5
        { get => _selectedTrait5; set { _selectedTrait5 = value; Recalculate(); OnPropertyChanged(); } }

        // --- 动态计算的面板数值 (只读) ---
        public double FinalHP { get; private set; }

        public double InitMana { get; private set; }
        public double MaxMana { get; private set; }
        public double FinalAD { get; private set; }
        public double FinalAP { get; private set; }
        public double FinalArmor { get; private set; }
        public double FinalMR { get; private set; }
        public double FinalAS { get; private set; }

        // 输出与承伤结果
        public double FinalPhysicalDPS { get; private set; }

        public double FinalMagicDPS { get; private set; }
        public double FinalPhysicalEHP { get; private set; }
        public double FinalMagicEHP { get; private set; }

        private TraitBase GetTrait(string name) => CalculatorViewModel.TraitDict.ContainsKey(name ?? "") ? CalculatorViewModel.TraitDict[name] : new TraitBase();

        private ItemBase GetItem(string name) => CalculatorViewModel.ItemDict.ContainsKey(name ?? "") ? CalculatorViewModel.ItemDict[name] : new ItemBase();

        // 核心动态计算逻辑
        private void Recalculate()
        {
            if (string.IsNullOrEmpty(SelectedHero) || !CalculatorViewModel.HeroDict.ContainsKey(SelectedHero))
            {
                ResetStats();
                return;
            }

            var hero = CalculatorViewModel.HeroDict[SelectedHero];
            double starMultiplier = StarLevel == 1 ? 1.0 : (StarLevel == 2 ? 1.8 : 3.24);

            // 获取装备和羁绊汇总
            var items = new[] { GetItem(SelectedItem1), GetItem(SelectedItem2), GetItem(SelectedItem3) };
            var traits = new[] { GetTrait(SelectedTrait1), GetTrait(SelectedTrait2), GetTrait(SelectedTrait3), GetTrait(SelectedTrait4), GetTrait(SelectedTrait5) };

            double totalItemHP = items.Sum(i => i.BonusHP);
            double totalItemAD = items.Sum(i => i.BonusAD);
            double totalItemAP = items.Sum(i => i.BonusAP);
            double totalItemArmor = items.Sum(i => i.BonusArmor);
            double totalItemMR = items.Sum(i => i.BonusMR);
            double totalItemAS = items.Sum(i => i.BonusAS);

            double totalTraitHP = traits.Sum(t => t.BonusHP);
            double totalTraitAD = traits.Sum(t => t.BonusAD);
            double totalTraitAP = traits.Sum(t => t.BonusAP);

            // 面板计算
            FinalHP = Math.Round((hero.HP * starMultiplier) + totalItemHP + totalTraitHP);
            FinalAD = Math.Round((hero.AD * starMultiplier) + totalItemAD + totalTraitAD);
            FinalAP = Math.Round(hero.AP + totalItemAP + totalTraitAP); // 法强通常不随星级翻倍
            FinalArmor = hero.Armor + totalItemArmor;
            FinalMR = hero.MR + totalItemMR;
            FinalAS = Math.Round(hero.AS * (1 + totalItemAS), 2);
            InitMana = hero.InitialMana;
            MaxMana = hero.MaxMana;

            // --- EHP 计算 (分物理/魔法) ---
            FinalPhysicalEHP = Math.Round(FinalHP * (1 + FinalArmor / 100.0));
            FinalMagicEHP = Math.Round(FinalHP * (1 + FinalMR / 100.0));

            // --- 动态 DPS 计算 (融合回蓝机制) ---
            double manaNeeded = MaxMana - InitMana;
            double attackManaPerSec = FinalAS * 10.0; // 普攻回蓝 (假设每次攻击回10蓝)
            double damageManaPerSec = DmgTakenPerSec * 0.01; // 受击回蓝 (假设承受伤害的1%转化为法力)
            double totalManaPerSec = attackManaPerSec + damageManaPerSec;

            // 避免除0异常，设定一个极大的默认周期
            double timeToCast = totalManaPerSec > 0 ? manaNeeded / totalManaPerSec : 999.0;

            // 1. 普攻 DPS (纯物理)
            double baseAutoAttackDps = FinalAD * FinalAS * (1 - hero.CritRate + hero.CritRate * 1.4);

            // 2. 技能 DPS (受法强影响)
            // 技能实际伤害 = 基础伤害 * 星级成长 * (法强/100)  [此处简化技能成长也采用同样星级系数]
            double skillActualDmg = hero.SkillBaseDmg * starMultiplier * (FinalAP / 100.0);
            double skillDps = skillActualDmg / timeToCast; // 将技能伤害分摊到施法周期中

            // 3. 汇总输出
            if (hero.IsMagicSkill)
            {
                FinalPhysicalDPS = Math.Round(baseAutoAttackDps, 1);
                FinalMagicDPS = Math.Round(skillDps, 1);
            }
            else
            {
                // 物理技能角色，技能伤害计入物理DPS
                FinalPhysicalDPS = Math.Round(baseAutoAttackDps + skillDps, 1);
                FinalMagicDPS = 0;
            }

            OnPropertyChanged(null); // 通知UI全部更新
        }

        private void ResetStats()
        {
            FinalHP = InitMana = MaxMana = FinalAD = FinalAP = FinalArmor = FinalMR = FinalAS = 0;
            FinalPhysicalDPS = FinalMagicDPS = FinalPhysicalEHP = FinalMagicEHP = 0;
            OnPropertyChanged(null);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;

        public RelayCommand(Action<object> execute) => _execute = execute;

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter) => _execute(parameter);

        public event EventHandler CanExecuteChanged
        { add { } remove { } }
    }
}