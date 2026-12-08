# 🌹 FloresApp — Empaque de Rosas

Aplicación móvil hecha con **.NET MAUI** y **SQLite** para registrar el empaque de cajas de rosas de exportación.
Funciona **sin internet**: todos los datos se guardan en el dispositivo.

---

## ▶️ Cómo ejecutarla

1. Abra `FloresApp.sln` en Visual Studio (con la carga de trabajo **.NET MAUI**).
2. Elija **Android Emulator** o **Windows Machine**.
3. Presione **▶ Ejecutar**.

> El proyecto usa .NET 10. Si su Visual Studio tiene .NET 9, en `FloresApp.csproj` cambie `net10.0` por `net9.0`.

---

## 📖 Guía de uso

### 1. Crear una caja
1. En **Cajas de exportación**, pulse **+ Nueva caja**.
2. Escriba el **cliente**, elija el **tipo de caja** y escriba el **código de etiqueta** (por ejemplo, `EXP-001`).
   - **QB**: hasta 4 bonches.
   - **HB**: hasta 8 bonches.
3. Pulse **Crear caja**.

### 2. Agregar bonches a la caja
1. Dentro de la caja, pulse **+ Bonche**.
2. Elija la **variedad**. Debajo verá el rango de longitud permitido.
3. Escriba el **bloque**, el **cosechador** y la **longitud en cm**.
   - Si la longitud está fuera del rango, aparece ✖ en rojo y no se podrá guardar.
   - Los **tallos se calculan solos**: 25, o 20 si el bonche mide 80 cm o más.
4. Si el bonche no pasa el control de calidad, active **¿Bonche rechazado?** y elija la causa.
5. Pulse **Guardar bonche**.

> Los bonches rechazados no ocupan espacio en la caja.

### 3. Revisar el resumen
En el detalle de la caja verá, actualizados al instante:
- bonches válidos / capacidad (por ejemplo, `3 / 4`),
- total de tallos,
- variedades distintas,
- bonches rechazados.

Toque un bonche de la lista para **editarlo o eliminarlo**.

### 4. Cerrar una caja
1. Pulse **Cerrar caja** y confirme.
2. Una caja cerrada queda **bloqueada**: no se puede editar.

No se puede cerrar una caja **vacía** ni una que tenga **solo bonches rechazados**.

### 5. Reabrir una caja
1. En una caja cerrada, pulse **Reabrir caja**.
2. Escriba el **motivo** (es obligatorio).
3. La caja vuelve al estado *Armando* y el motivo queda registrado.

### 6. Ver el reporte de rechazos
En la pantalla principal, pulse **Rechazos** (arriba a la derecha) para ver:
- total de bonches rechazados, porcentaje y tallos perdidos,
- rechazos por causa y por cosechador,
- detalle de cada bonche rechazado.

---

## 📋 Reglas que controla la app

| # | Regla |
|---|-------|
| 1 | Caja QB: máximo 4 bonches; caja HB: máximo 8 (los rechazados no cuentan). |
| 2 | La longitud del bonche debe estar dentro del rango de su variedad. |
| 3 | Cada bonche tiene 25 tallos, salvo los de 80 cm o más, que tienen 20. |
| 4 | La caja muestra en tiempo real sus bonches, tallos y variedades. |
| 5 | Una caja cerrada no se edita; para reabrirla hay que indicar el motivo. |
| 6 | No se puede cerrar una caja vacía ni una con solo bonches rechazados. |

---

## 🗂️ Estructura del proyecto

```
FloresApp/
├── Models/      → Variedad, Caja (maestro), Bonche (detalle)
├── Services/    → acceso a SQLite y reglas de negocio
└── Views/       → Lista de cajas, Detalle de caja, Bonche, Reporte de rechazos
```

Proyecto académico — Carrera de Ingeniería de Software, Universidad Técnica del Norte.
