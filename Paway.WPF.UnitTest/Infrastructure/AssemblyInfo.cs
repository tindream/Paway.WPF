using Xunit.v3;
using Xunit.Sdk;

//这批测试共用同一个 WPF Application、同一个 STA Dispatcher(UiThread)，且动画类用例对时序敏感，
//并行执行容易变成偶发失败；原 NUnit 下本来就是串行跑的。
//v3 里老的 CollectionBehavior(DisableTestParallelization/MaxParallelThreads) 已标为过时(CS0619)，
//改为 ParallelizationAttribute（命名空间是 Xunit.v3，不是 Xunit）。
[assembly: Parallelization(Mode = ParallelMode.None)]
