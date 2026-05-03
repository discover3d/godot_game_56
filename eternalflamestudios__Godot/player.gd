extends CharacterBody2D

var can_grenade: bool = true
var can_shoot: bool = true

signal laser_fired(pos)
signal grenade_launched(pos, dir)

func _process(delta):
	look_at(get_global_mouse_position())

	var dir = Input.get_vector("a", "d", "w", "s")
	velocity = dir * 500
	move_and_slide();
	
	if Input.is_action_pressed("lmb"):
		shoot()
	
	if Input.is_action_pressed("rmb"):
		grenade()

func shoot():
	if can_shoot: 
		var projectile_markers = $ProjectileStartPositions.get_children()
		var pos = projectile_markers[randi() % projectile_markers.size()]
		can_shoot = false
		laser_fired.emit(pos.global_position)
		$LaserCooldownTimer.start()
		
func grenade():
	if can_grenade:
		can_grenade = false
		$GrenadeCooldownTimer.start()
		
		var projectile_markers = $ProjectileStartPositions.get_children()
		var pos = projectile_markers[0].global_position
		var direction = (get_viewport().get_mouse_position() - pos).normalized()
		grenade_launched.emit(pos, direction)


func _on_shoot_reload():
	can_shoot = true

func _on_grenade_reload():
	can_grenade = true
