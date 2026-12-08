# FloresApp — Empaque de Rosas

Aplicación móvil hecha con **.NET MAUI** y **SQLite** para registrar el empaque de cajas de rosas de exportación.
Funciona **sin internet**: todos los datos se guardan en el dispositivo.

---

## Cómo ejecutarla

1. Abra `FloresApp.sln` en Visual Studio (con la carga de trabajo **.NET MAUI**).
2. Elija **Android Emulator** o **Windows Machine**.
3. Presione **Ejecutar**.

> El proyecto usa .NET 10. Si su Visual Studio tiene .NET 9, en `FloresApp.csproj` cambie `net10.0` por `net9.0`.

---

## Guía de uso

### 1. Lista de cajas

Es la pantalla principal. Muestra todas las cajas con su estado (*Armando* o *Cerrada*) y un resumen de bonches, tallos y variedades.
Desde aquí se crea una caja nueva con **+ Nueva caja** y se abre el reporte con **Rechazos**.

<p align="center"><img src="docs/capturas/01-lista-cajas.webp" width="300" alt="Lista de cajas"></p>

### 2. Crear una caja

1. Pulse **+ Nueva caja**.
2. Escriba el **cliente**, elija el **tipo de caja** y escriba el **código de etiqueta** (por ejemplo, `EXP-001`).
   - **QB**: hasta 4 bonches.
   - **HB**: hasta 8 bonches.
3. Pulse **Crear caja**.

<p align="center"><img src="docs/capturas/02-nueva-caja.webp" width="300" alt="Nueva caja"></p>

### 3. Agregar un bonche

1. Dentro de la caja, pulse **+ Bonche**.
2. Elija la **variedad**. Debajo aparece el rango de longitud permitido.
3. Escriba el **bloque**, el **cosechador** y la **longitud en cm**.
4. Si el bonche no pasa el control de calidad, active **¿Bonche rechazado?** y elija la causa.
5. Pulse **Guardar bonche**.

La app valida la longitud mientras se escribe y calcula los tallos automáticamente (25, o 20 si el bonche mide 80 cm o más).

| Longitud fuera de rango (no se puede guardar) | Longitud válida y bonche rechazado |
|:---:|:---:|
| <img src="docs/capturas/03-longitud-fuera-de-rango.webp" width="300" alt="Longitud fuera de rango"> | <img src="docs/capturas/04-longitud-valida-rechazo.webp" width="300" alt="Longitud válida y rechazo"> |

### 4. Revisar el resumen de la caja

Cada vez que se guarda un bonche, la caja muestra al instante los bonches válidos sobre la capacidad, el total de tallos, las variedades distintas y los rechazados.

| Primer bonche (1/4) | Caja QB llena (4/4, 100 tallos, 3 variedades) |
|:---:|:---:|
| <img src="docs/capturas/05-resumen-tiempo-real.webp" width="300" alt="Resumen en tiempo real"> | <img src="docs/capturas/06-caja-llena.webp" width="300" alt="Caja llena"> |

Toque un bonche de la lista para **editarlo o eliminarlo**:

<p align="center"><img src="docs/capturas/11-editar-bonche.webp" width="300" alt="Editar bonche"></p>

### 5. Cerrar una caja

Pulse **Cerrar caja** y confirme. La caja queda **bloqueada**: sus datos no se pueden editar y solo aparece el botón **Reabrir caja**.

La app no permite cerrar una caja **vacía** ni una que tenga **solo bonches rechazados**.

| Caja cerrada (solo lectura) | Intento de cerrar una caja con solo rechazados |
|:---:|:---:|
| <img src="docs/capturas/07-caja-cerrada.webp" width="300" alt="Caja cerrada"> | <img src="docs/capturas/10-cierre-solo-rechazados.webp" width="300" alt="Cierre bloqueado"> |

### 6. Reabrir una caja

1. En una caja cerrada, pulse **Reabrir caja**.
2. Escriba el **motivo**: es obligatorio.
3. La caja vuelve al estado *Armando* y el motivo queda registrado con su fecha.

| Motivo obligatorio | Caja reabierta con el motivo registrado |
|:---:|:---:|
| <img src="docs/capturas/08-reabrir-motivo.webp" width="300" alt="Reabrir con motivo"> | <img src="docs/capturas/09-caja-reabierta.webp" width="300" alt="Caja reabierta"> |

### 7. Ver el reporte de rechazos

En la pantalla principal, pulse **Rechazos** para ver el total de bonches rechazados, el porcentaje, los tallos perdidos, los rechazos por causa y por cosechador, y el detalle de cada bonche rechazado.

<p align="center"><img src="docs/capturas/12-reporte-rechazos.webp" width="300" alt="Reporte de rechazos"></p>

---

## Reglas que controla la app

| # | Regla | Evidencia |
|---|-------|-----------|
| 1 | Caja QB: máximo 4 bonches; caja HB: máximo 8 (los rechazados no cuentan). | Secciones 4 y 5 |
| 2 | La longitud del bonche debe estar dentro del rango de su variedad. | Sección 3 |
| 3 | Cada bonche tiene 25 tallos, salvo los de 80 cm o más, que tienen 20. | Secciones 3 y 4 |
| 4 | La caja muestra en tiempo real sus bonches, tallos y variedades. | Sección 4 |
| 5 | Una caja cerrada no se edita; para reabrirla hay que indicar el motivo. | Secciones 5 y 6 |
| 6 | No se puede cerrar una caja vacía ni una con solo bonches rechazados. | Sección 5 |

---

## Estructura del proyecto

```
FloresApp/
├── Models/      → Variedad, Caja (maestro), Bonche (detalle)
├── Services/    → acceso a SQLite y reglas de negocio
└── Views/       → Lista de cajas, Detalle de caja, Bonche, Reporte de rechazos
```

Proyecto académico — Carrera de Ingeniería de Software, Universidad Técnica del Norte.
