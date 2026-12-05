open System

// この例では全ての振幅を実数で表せる。状態は更新せず、新しい値を返す。
type State = {
    Qubits: int
    Target: int
    Amplitudes: float list
}

let initialState qubits target =
    let count = 1 <<< qubits
    { Qubits = qubits
      Target = target
      Amplitudes = List.replicate count (1.0 / sqrt (float count)) }

// 教材用オラクル。実際の探索では対象を判定する回路が必要。
let markTarget state =
    let amplitudes =
        state.Amplitudes
        |> List.mapi (fun index amplitude ->
            if index = state.Target then -amplitude else amplitude)
    { state with Amplitudes = amplitudes }

// 全振幅を平均の周りに反転する。
let diffuse state =
    let average = List.average state.Amplitudes
    { state with Amplitudes = state.Amplitudes |> List.map (fun a -> 2.0 * average - a) }

let groverStep state = state |> markTarget |> diffuse
let probability amplitude = amplitude * amplitude

let show step state =
    let total = state.Amplitudes |> List.sumBy probability
    let targetProbability = state.Amplitudes |> List.item state.Target |> probability
    printfn "\n反復 %d: 正解の測定確率 %.2f%% / 確率合計 %.6f" step (100.0 * targetProbability) total
    state.Amplitudes
    |> List.iteri (fun index amplitude ->
        let bits = Convert.ToString(index, 2).PadLeft(state.Qubits, '0')
        let marker = if index = state.Target then " ← 正解" else ""
        printfn "  |%s⟩  振幅 %+.5f  確率 %.2f%%%s" bits amplitude (100.0 * probability amplitude) marker)

let qubits, target, steps = 3, 5, 4
let first = initialState qubits target
printfn "候補 %d 個、正解 |101⟩。オラクルは教材用に正解を直接参照します。" first.Amplitudes.Length

// 各反復の状態を保持し、計算と表示を分ける。
Seq.unfold (fun (step, state) ->
    if step > steps then None
    else Some ((step, state), (step + 1, groverStep state))) (0, first)
|> Seq.iter (fun (step, state) -> show step state)
