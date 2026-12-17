# EXAMEN_PARCIAL_INVENTARIO-
# Caso 4 – Control de Inventario

Nombre: Giamcarlo Asencio Robles
Matrícula: 2025-3103

## Descripción

Aplicación en C# (Windows Forms) para el almacén "La Económica". Controla las entradas y salidas de un producto y avisa cuándo reponerlo.

## Datos de entrada

Código, producto, costo, existencia, mínimo, movimiento y tipo de movimiento (entrada o salida).

## Proceso

- Registrar: valida los datos, los guarda en variables, calcula el valor del inventario (existencia × costo) y bloquea los campos.
- Aplicar: suma (entrada) o resta (salida) el movimiento y actualiza la existencia y el valor. Una salida no puede superar la existencia. Si la existencia es menor o igual al mínimo, avisa que hay que reponer.
- Nuevo producto: limpia y desbloquea los campos.
- Salir: pide confirmación y cierra.

# Salida

Existencia actual y valor del inventario, junto con mensajes de error, advertencia, pregunta e información.

# Capturas

<img width="411" height="233" alt="image" src="https://github.com/user-attachments/assets/dcc4f383-4a8d-4a79-8254-84d745a5218f" />

<img width="513" height="267" alt="image" src="https://github.com/user-attachments/assets/eb651c1d-9e3c-44eb-b083-0d80a244e550" />

<img width="1344" height="761" alt="image" src="https://github.com/user-attachments/assets/cacf09d5-7e16-4209-9de7-60a193d0ae91" />

<img width="1344" height="761" alt="image" src="https://github.com/user-attachments/assets/0edf4055-2ba9-4baa-a752-ff055a6484f9" />

<img width="1344" height="761" alt="image" src="https://github.com/user-attachments/assets/33b7fb1f-9de0-47e2-a0a3-689571b507b1" />

<img width="1344" height="761" alt="image" src="https://github.com/user-attachments/assets/14597641-e45b-4cd4-b7d0-442581c48965" />
