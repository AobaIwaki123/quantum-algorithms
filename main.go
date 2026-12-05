package main

import (
	"flag"
	"fmt"
	"math"
	"os"
	"slices"
)

// State は各候補の振幅を保持する。今回の回路では振幅は実数で足りる。
type State struct {
	Qubits     int
	Target     int
	Amplitudes []float64
}

// NewState は全候補が同じ確率で測定される状態を用意する。
func NewState(qubits, target int) State {
	size := 1 << qubits
	state := State{Qubits: qubits, Target: target, Amplitudes: make([]float64, size)}
	for i := range state.Amplitudes {
		state.Amplitudes[i] = 1 / math.Sqrt(float64(size))
	}
	return state
}

// MarkTarget は正解の振幅の符号を反転する教材用のオラクル。
func MarkTarget(state State) State {
	next := state
	next.Amplitudes = slices.Clone(state.Amplitudes)
	next.Amplitudes[state.Target] *= -1
	return next
}

// Diffuse は各振幅を全振幅の平均について反転する。
func Diffuse(state State) State {
	var sum float64
	for _, amplitude := range state.Amplitudes {
		sum += amplitude
	}
	average := sum / float64(len(state.Amplitudes))
	next := state
	next.Amplitudes = make([]float64, len(state.Amplitudes))
	for i, amplitude := range state.Amplitudes {
		next.Amplitudes[i] = 2*average - amplitude
	}
	return next
}

// GroverStep は正解をマークし、振幅を拡散した次の状態を返す。
func GroverStep(state State) State {
	marked := MarkTarget(state)
	return Diffuse(marked)
}

func (s State) Show(step int) {
	var total float64
	for _, amplitude := range s.Amplitudes {
		total += amplitude * amplitude
	}
	fmt.Printf("\n反復 %d: 正解の測定確率 %.2f%% / 確率合計 %.6f\n", step, 100*s.Amplitudes[s.Target]*s.Amplitudes[s.Target], total)
	for i, amplitude := range s.Amplitudes {
		marker := ""
		if i == s.Target {
			marker = " ← 正解"
		}
		fmt.Printf("  |%0*b⟩  振幅 %+8.5f  確率 %6.2f%%%s\n", s.Qubits, i, amplitude, 100*amplitude*amplitude, marker)
	}
}

func main() {
	qubits := flag.Int("qubits", 3, "量子ビット数 (1〜10)")
	target := flag.Int("target", 5, "正解の状態番号")
	steps := flag.Int("steps", 4, "反復回数 (0〜100)")
	flag.Parse()
	if *qubits < 1 || *qubits > 10 || *steps < 0 || *steps > 100 {
		fmt.Fprintln(os.Stderr, "qubits は 1〜10、steps は 0〜100 を指定してください")
		os.Exit(2)
	}
	if *target < 0 || *target >= 1<<*qubits {
		fmt.Fprintln(os.Stderr, "target が候補の範囲外です")
		os.Exit(2)
	}
	state := NewState(*qubits, *target)
	fmt.Printf("候補 %d 個、正解 |%0*b⟩。オラクルは教材用に正解を直接参照します。\n", len(state.Amplitudes), state.Qubits, state.Target)
	state.Show(0)
	for step := 1; step <= *steps; step++ {
		state = GroverStep(state)
		state.Show(step)
	}
}
