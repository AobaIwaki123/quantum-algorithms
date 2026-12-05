using System.Globalization;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

const int qubits = 3;
const int target = 5;
const int steps = 4;

var state = Grover.InitialState(qubits, target);
Console.WriteLine($"候補 {state.Amplitudes.Length} 個、正解 |101⟩。オラクルは教材用に正解を直接参照します。");
Grover.Show(0, state);
for (var step = 1; step <= steps; step++)
{
    state = Grover.Step(state);
    Grover.Show(step, state);
}

// この回路では振幅を実数で表せる。
record State(int Qubits, int Target, double[] Amplitudes);

static class Grover
{
    public static State InitialState(int qubits, int target)
    {
        var count = 1 << qubits;
        var amplitude = 1.0 / Math.Sqrt(count);
        return new State(qubits, target, Enumerable.Repeat(amplitude, count).ToArray());
    }

    // 教材用オラクル。元の配列は変更しない。
    public static State MarkTarget(State state)
    {
        var next = (double[])state.Amplitudes.Clone();
        next[state.Target] *= -1;
        return state with { Amplitudes = next };
    }

    // 全振幅を平均の周りに反転し、新しい状態を返す。
    public static State Diffuse(State state)
    {
        var average = state.Amplitudes.Average();
        var next = state.Amplitudes.Select(amplitude => 2 * average - amplitude).ToArray();
        return state with { Amplitudes = next };
    }

    public static State Step(State state) => Diffuse(MarkTarget(state));

    public static void Show(int step, State state)
    {
        var targetAmplitude = state.Amplitudes[state.Target];
        var total = state.Amplitudes.Sum(amplitude => amplitude * amplitude);
        Console.WriteLine($"\n反復 {step}: 正解の測定確率 {100 * targetAmplitude * targetAmplitude:F2}% / 確率合計 {total:F6}");
        for (var index = 0; index < state.Amplitudes.Length; index++)
        {
            var amplitude = state.Amplitudes[index];
            var bits = Convert.ToString(index, 2).PadLeft(state.Qubits, '0');
            var marker = index == state.Target ? " ← 正解" : "";
            Console.WriteLine($"  |{bits}⟩  振幅 {amplitude:+0.00000;-0.00000;+0.00000}  確率 {100 * amplitude * amplitude:F2}%{marker}");
        }
    }
}
