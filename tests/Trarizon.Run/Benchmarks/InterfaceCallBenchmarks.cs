using BenchmarkDotNet.Attributes;
using System.Runtime.CompilerServices;

namespace Trarizon.Run.Benchmarks;

[DisassemblyDiagnoser(
    printSource: true,
    exportCombinedDisassemblyReport: true)]
[MemoryDiagnoser]
public class InterfaceCallBenchmarks
{
    public interface IA
    {
        int Method();
    }

    public sealed class A : IA
    {
        private readonly int _value = 42;
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Method() => _value;
    }

    // obj 是入参 object，实际运行时类型始终为 A
    private readonly object _obj = new A();

    [Benchmark]
    public int CastToA()
    {
        return ((A)_obj).Method();
    }

    [Benchmark]
    public int CastToInterface()
    {
        return ((IA)_obj).Method();
    }

    [Benchmark]
    public int UnsafeAsInterface()
    {
        return Unsafe.As<IA>(_obj).Method();
    }

    [Benchmark]
    public int UnsafeAsAThenCastInterface()
    {
        return ((IA)Unsafe.As<A>(_obj)).Method();
    }
}