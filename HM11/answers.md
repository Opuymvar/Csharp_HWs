1
A) Console.WriteLine($"{oldScore} -> {newScore}");
B) оператор ?. проверяет, не равен ли делегат null. Если на делегат никто не подписан и он равен null, вызов не произойдёт.Если убрать проверку и попытаться вызвать пустой делегат = NullReferenceException
C)Проблема другие классы могут не только подписываться на него, но и полностью изменять его, удалять все подписки или самостоятельно вызывать его.
public event OnScoreChanged? ScoreChanged;

2)
public Action<string>? NotifyPlayer;
public Func<int, float, int>? CalculateDamage;
public Predicate<Enemy>? IsEnemyAlive;

3)
A)Лог: подобран Меч \n Звук: подобрание Меч
B)ничего не произойдёт.
C) да если записать в один делегат сохранённый в print :
Action<string> print = item => Console.WriteLine(item);

onItemPicked += print;

onItemPicked -= print;
