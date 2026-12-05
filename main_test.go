package main

import (
	"math"
	"slices"
	"testing"
)

func TestStateTransitions(t *testing.T) {
	initial := NewState(3, 5)
	original := slices.Clone(initial.Amplitudes)
	marked := MarkTarget(initial)
	markedCopy := slices.Clone(marked.Amplitudes)
	next := Diffuse(marked)
	if !slices.Equal(initial.Amplitudes, original) || !slices.Equal(marked.Amplitudes, markedCopy) {
		t.Fatal("状態遷移が入力を変更した")
	}
	if math.Abs(next.Amplitudes[5]*next.Amplitudes[5]-0.78125) > 1e-12 {
		t.Fatalf("1回の反復後の正解確率が不正: %v", next.Amplitudes[5]*next.Amplitudes[5])
	}
	second := GroverStep(next)
	if math.Abs(second.Amplitudes[5]*second.Amplitudes[5]-0.9453125) > 1e-12 {
		t.Fatalf("2回の反復後の正解確率が不正: %v", second.Amplitudes[5]*second.Amplitudes[5])
	}
}
