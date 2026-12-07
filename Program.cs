using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Pwc2Bench.Impl;

namespace Pwc2Bench;


public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=====");
        EqTest();
        Console.WriteLine("=====");
        BenchmarkRunner.Run<PwcBenchmarks>();
        Console.WriteLine("=====");
    }
    
    private static void EqTest()
    {
        const int n = 65536;
        
        var input = new byte[n];
        for (var x = 0; x < n; x++) input[x] = (byte) x;
        // or
        // Random.Shared.NextBytes(input);
        
        // Current
        for (var num = 1; num <= n; num++)
        {
            var pdbOrigBytes = new byte[num];
            Array.Copy(input, pdbOrigBytes, num);
            
            var centuryDecryptBytes = new byte[num];
            Array.Copy(input,  centuryDecryptBytes, num);
            
            PdbPwcDecrypt.CenturyPdbPwc(pdbOrigBytes);  // baseline
            CenturyDecryptPWC.CenturyDecrypt(centuryDecryptBytes);  // current

            if (!pdbOrigBytes.AsSpan().SequenceEqual(centuryDecryptBytes))
            {
                Console.WriteLine("CenturyDecrypt: NOT EQUAL AT LENGTH " + num);
            }
        }

        // Proposed
        for (var num = 1; num <= n; num++)
        {
            var pdbOrigBytes = new byte[num];
            Array.Copy(input, pdbOrigBytes, num);
            
            var pwc2PreparseBytes = new byte[num];
            Array.Copy(input,  pwc2PreparseBytes, num);

            PdbPwcDecrypt.CenturyPdbPwc(pdbOrigBytes);  // baseline
            PWC2.Preparse(pwc2PreparseBytes);   // proposed
            
            if (!pdbOrigBytes.AsSpan().SequenceEqual(pwc2PreparseBytes))
            {
                Console.WriteLine("Preparse: NOT EQUAL AT LENGTH " + num);
            }
        }
    }
}

[WarmupCount(5)]
[IterationCount(16)]
[InvocationCount(1024*1024*2)]
public class PwcBenchmarks
{
    private byte[] _data = [];
    
    [Params(256, 4096, 65536, 1048576)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _data = new byte[Size];
        for (var x = 0; x < Size; x++) _data[x] = (byte) x;
    }
    
    [Benchmark(Baseline = true)]
    public void CenturyPdbPwc() => PdbPwcDecrypt.CenturyPdbPwc(_data);
    
    [Benchmark]
    public void CenturyDecrypt() => CenturyDecryptPWC.CenturyDecrypt(_data);
    
    [Benchmark]
    public void Preparse() => PWC2.Preparse(_data);
}
