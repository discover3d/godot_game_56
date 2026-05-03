extends StaticBody2D

signal gate_exited
signal gate_entered 

func _on_gate_entered(_body):
	gate_entered.emit()
	
func _on_gate_exited(_body):
	gate_exited.emit()
