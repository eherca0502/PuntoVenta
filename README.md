# 🛒 Sistema de Punto de Venta

Aplicación de escritorio desarrollada en **C# con Windows Forms y SQL Server** para administrar las operaciones principales de un punto de venta.

El sistema permite gestionar productos, empleados y usuarios, controlar el inventario, realizar ventas, procesar diferentes formas de pago, calcular el cambio, generar e imprimir tickets y consultar el historial de ventas.

Cuenta además con un sistema de autenticación que diferencia las funciones disponibles según el **rol del usuario**.

---

## 🚀 Características

### 🔐 Inicio de sesión

El sistema cuenta con autenticación mediante usuario y contraseña.

Las contraseñas se almacenan utilizando un hash **SHA-256** antes de compararse con la información almacenada en la base de datos.

El acceso depende del rol asignado al usuario:

* **Administrador**
* **Empleado**

### 👨‍💼 Administrador

Los usuarios con rol de administrador tienen acceso a las funciones administrativas del sistema:

* Gestión de productos.
* Gestión de empleados.
* Visualización de empleados.
* Visualización de productos.
* Historial de ventas.
* Configuración del sistema.
* Acceso al punto de venta.

### 🧑‍💻 Empleado

Los empleados pueden acceder al módulo de punto de venta para:

* Buscar productos.
* Agregar productos a una venta.
* Modificar cantidades.
* Eliminar productos.
* Seleccionar forma de pago.
* Procesar cobros.
* Generar tickets.
* Imprimir tickets.

---

## 🛍️ Punto de venta

El módulo principal permite realizar operaciones de venta desde una interfaz diseñada para agilizar el proceso de cobro.

### Agregar productos

Los productos pueden buscarse mediante:

* Código.
* Nombre.

También permite introducir directamente una cantidad junto con el nombre del producto.

Ejemplo:

```text
3 Coca Cola
```

El sistema interpreta:

```text
Cantidad: 3
Producto: Coca Cola
```

Si no se especifica una cantidad, se utiliza:

```text
Cantidad: 1
```

---

## 📦 Control de inventario

Antes de agregar un producto a la venta, el sistema consulta su existencia disponible.

Si la cantidad solicitada supera el stock disponible, se muestra una advertencia:

```text
Stock insuficiente
```

Una vez confirmada una venta, el inventario se actualiza automáticamente:

```text
Stock nuevo = Stock actual - Cantidad vendida
```

Esto permite mantener actualizado el inventario después de cada operación.

---

## 💰 Cálculo de ventas

El sistema calcula automáticamente el subtotal de cada producto:

```text
Subtotal = Precio × Cantidad
```

Y posteriormente obtiene el total de la venta:

```text
Total = Σ Subtotales
```

El total se actualiza conforme se agregan o eliminan productos del carrito.

---

## 💳 Formas de pago

Actualmente el sistema permite seleccionar entre:

### 💵 Efectivo

Al seleccionar efectivo:

1. Se muestra la ventana de cobro.
2. Se introduce el efectivo recibido.
3. Se valida que sea suficiente.
4. Se calcula automáticamente el cambio.
5. Se confirma la venta.

```text
Cambio = Efectivo recibido - Total
```

### 💳 Tarjeta

Al seleccionar tarjeta:

1. Se muestra el total a pagar.
2. El usuario confirma la operación.
3. La venta se registra como pagada con tarjeta.
4. No se genera cambio.

---

## 🧾 Generación de tickets

Después de completar una venta, el sistema genera un ticket con información como:

* Productos vendidos.
* Cantidades.
* Precios.
* Subtotales.
* Total.
* Forma de pago.
* Efectivo recibido.
* Cambio.

El sistema utiliza **iTextSharp** para la generación del documento.

---

## 🖨️ Impresión de tickets

Además de generar el ticket, el sistema incorpora un servicio independiente para enviarlo a impresión.

El proceso de venta puede realizar:

```text
Venta
  ↓
Generar ticket
  ↓
Imprimir ticket
```

Si ocurre algún problema durante la generación o impresión, el sistema muestra el error al usuario sin impedir que la venta quede registrada.

---

## 📊 Historial de ventas

El módulo de historial permite consultar las ventas almacenadas en la base de datos.

Muestra información como:

* ID de venta.
* Fecha.
* Total.
* Forma de pago.

También calcula el total vendido de los registros mostrados.

### 🔎 Filtros

Las ventas pueden filtrarse mediante:

* Fecha.
* Forma de pago.

Formas de pago disponibles:

```text
Todos
Efectivo
Tarjeta
```

Esto permite consultar rápidamente las ventas realizadas en una fecha determinada.

---

## 📦 Gestión de productos

El sistema incluye un módulo administrativo para gestionar el catálogo de productos.

Los productos manejan información como:

| Campo  | Descripción                |
| ------ | -------------------------- |
| ID     | Identificador del producto |
| Código | Código del producto        |
| Nombre | Nombre del producto        |
| Precio | Precio de venta            |
| Stock  | Existencia disponible      |
| Activo | Estado del producto        |

Los productos pueden marcarse como activos o inactivos para controlar cuáles pueden utilizarse en las ventas.

---

## 👥 Gestión de empleados

El sistema cuenta con módulos para administrar empleados.

Permite consultar la información registrada y gestionar los empleados desde el área administrativa.

Los usuarios tienen asociado un rol que determina el acceso a las diferentes funciones de la aplicación.

---

## 🔄 Transacciones de base de datos

Las operaciones de venta utilizan una **transacción SQL** para mantener la consistencia de la información.

El proceso funciona de la siguiente manera:

```text
Inicio de transacción
        ↓
Registrar venta
        ↓
Registrar detalle de venta
        ↓
Actualizar inventario
        ↓
¿Todo correcto?
   ↙           ↘
 Sí             No
 ↓               ↓
COMMIT        ROLLBACK
```

Si todas las operaciones se completan correctamente, se ejecuta:

```text
COMMIT
```

Si ocurre algún error:

```text
ROLLBACK
```

Esto evita que una venta quede registrada parcialmente.

---

## 🗄️ Base de datos

El proyecto utiliza **Microsoft SQL Server**.

El script de la base de datos se encuentra dentro del proyecto:

```text
PuntoVenta.sql
```

Entre las principales tablas utilizadas se encuentran:

### `usuarios`

Almacena las cuentas utilizadas para acceder al sistema.

| Campo      | Descripción         |
| ---------- | ------------------- |
| id         | Identificador       |
| nombre     | Nombre del usuario  |
| usuario    | Nombre de acceso    |
| contrasena | Hash de contraseña  |
| rol        | Rol del usuario     |
| activo     | Estado de la cuenta |

### `productos`

Almacena el catálogo de productos.

| Campo  | Descripción         |
| ------ | ------------------- |
| id     | Identificador       |
| codigo | Código del producto |
| nombre | Nombre              |
| precio | Precio              |
| stock  | Existencias         |
| activo | Estado              |

### `ventas`

Registra las ventas realizadas.

| Campo      | Descripción       |
| ---------- | ----------------- |
| id         | Identificador     |
| fecha      | Fecha de la venta |
| total      | Total vendido     |
| forma_pago | Forma de pago     |

### `detalle_venta`

Almacena los productos pertenecientes a cada venta.

| Campo       | Descripción       |
| ----------- | ----------------- |
| id          | Identificador     |
| venta_id    | Venta relacionada |
| producto_id | Producto vendido  |
| cantidad    | Cantidad          |
| precio      | Precio unitario   |
| subtotal    | Subtotal          |

### Relación de ventas

```text
usuarios

productos
    │
    │
    ▼
detalle_venta
    │
    │
    ▼
ventas
```

---

## 🔐 Seguridad

Las contraseñas no se almacenan directamente en texto plano.

Antes de realizar la consulta de autenticación, la contraseña introducida se transforma mediante **SHA-256**:

```text
Contraseña
    ↓
SHA-256
    ↓
Hash
    ↓
Comparación con SQL Server
```

Además, las consultas principales utilizan parámetros SQL, por ejemplo:

```csharp
cmd.Parameters.AddWithValue("@u", txtUsuario.Text);
```

Esto ayuda a evitar que los valores introducidos directamente por el usuario formen parte de la consulta SQL.

> Para un entorno de producción se recomienda utilizar algoritmos especializados para almacenamiento de contraseñas, como BCrypt, Argon2 o PBKDF2, en lugar de SHA-256 sin salt.

---

## ⌨️ Atajos de teclado

El punto de venta incorpora atajos para agilizar las operaciones.

| Tecla   | Acción                                 |
| ------- | -------------------------------------- |
| `Enter` | Agregar producto desde búsqueda rápida |
| `F4`    | Eliminar producto seleccionado         |
| `F8`    | Abrir proceso de cobro                 |

Estos atajos permiten reducir el uso del mouse durante el proceso de venta.

---

## 🏗️ Arquitectura del proyecto

El proyecto organiza parte de su lógica en diferentes carpetas y servicios:

```text
PuntoVenta/
│
├── Clases/
│   ├── DetalleVenta.cs
│   └── VentaService.cs
│
├── Datos/
│   └── Conexion.cs
│
├── Servicios/
│   ├── EmpleadoService.cs
│   ├── PrintService.cs
│   └── TicketService.cs
│
├── Utils/
│   └── Seguridad.cs
│
├── FrmLogin.cs
├── FrmPOS.cs
├── FrmCobro.cs
├── FrmProductos.cs
├── FrmEmpleados.cs
├── FrmHVentas.cs
├── FrmCCaja.cs
├── FrmConfiguracion.cs
├── FrmMenuAdmin.cs
│
├── Program.cs
├── PuntoVenta.csproj
└── PuntoVenta.sql
```

### Separación de responsabilidades

**`Datos`**

Contiene la conexión con SQL Server.

**`Clases`**

Contiene modelos y lógica relacionada con las operaciones de venta.

**`Servicios`**

Contiene funcionalidades específicas como:

* Generación de tickets.
* Impresión.
* Gestión de empleados.

**`Utils`**

Contiene utilidades generales, como el procesamiento de contraseñas.

**Forms**

Contienen las interfaces gráficas y la interacción con el usuario.

---

## 🛠️ Tecnologías utilizadas

* **C#**
* **.NET 10**
* **Windows Forms**
* **Microsoft SQL Server**
* **Microsoft.Data.SqlClient**
* **iTextSharp 5.5.13.5**
* **Visual Studio**

---

## 📦 Dependencias

El proyecto utiliza:

```xml
<PackageReference Include="iTextSharp" Version="5.5.13.5" />
<PackageReference Include="Microsoft.Data.SqlClient" Version="6.1.4" />
```

---

## 💻 Requisitos

Para ejecutar el proyecto se necesita:

* Windows.
* Visual Studio compatible con **.NET 10**.
* .NET 10 SDK.
* SQL Server.
* SQL Server Management Studio, opcional.
* Una instancia de SQL Server configurada para aceptar la conexión utilizada por el proyecto.

---

## ⚙️ Instalación

### 1. Clonar el repositorio

```bash
git clone https://github.com/USUARIO/PuntoVenta.git
```

### 2. Abrir el proyecto

Abrir:

```text
PuntoVenta.slnx
```

desde Visual Studio.

### 3. Configurar SQL Server

Ejecutar el archivo:

```text
PuntoVenta.sql
```

en SQL Server Management Studio.

Esto crea la base de datos y las tablas necesarias para el funcionamiento del sistema.

### 4. Configurar la conexión

Revisar:

```text
Datos/Conexion.cs
```

y establecer correctamente:

```text
Servidor
Base de datos
Autenticación
```

según la configuración local de SQL Server.

### 5. Restaurar dependencias

Visual Studio restaurará los paquetes NuGet del proyecto.

### 6. Ejecutar

Compilar la solución y ejecutar la aplicación desde Visual Studio.

---

## 🔄 Flujo de una venta

```text
             ┌───────────────┐
             │   Iniciar     │
             │    sesión     │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │   Punto de    │
             │     venta     │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Buscar        │
             │ producto      │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Validar stock │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Agregar al    │
             │ carrito       │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Calcular      │
             │ total         │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Seleccionar   │
             │ forma de pago │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Confirmar     │
             │ cobro         │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Registrar     │
             │ venta +       │
             │ detalles      │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Actualizar    │
             │ inventario    │
             └───────┬───────┘
                     │
                     ▼
             ┌───────────────┐
             │ Generar e     │
             │ imprimir      │
             │ ticket        │
             └───────────────┘
```

---

## 🎯 Objetivo del proyecto

El objetivo es desarrollar un sistema de punto de venta funcional capaz de centralizar las operaciones básicas de un negocio, desde la administración del catálogo e inventario hasta el registro de ventas y generación de comprobantes.

El proyecto permite aplicar conocimientos de:

* Programación orientada a objetos.
* C# y Windows Forms.
* SQL Server.
* Consultas SQL parametrizadas.
* Transacciones de base de datos.
* CRUD.
* Control de inventario.
* Manejo de sesiones y roles.
* Procesamiento de pagos.
* Generación de documentos.
* Impresión.
* Manejo de eventos.
* Arquitectura y separación de responsabilidades.

---

## 🔮 Posibles mejoras

* [ ] Implementar BCrypt, Argon2 o PBKDF2 para las contraseñas.
* [ ] Agregar recuperación de contraseña.
* [ ] Implementar permisos más específicos por módulo.
* [ ] Agregar códigos de barras mediante lector.
* [ ] Incorporar búsqueda avanzada de productos.
* [ ] Agregar categorías de productos.
* [ ] Agregar proveedores.
* [ ] Implementar compras y entradas de inventario.
* [ ] Agregar alertas de stock bajo.
* [ ] Crear dashboard con estadísticas de ventas.
* [ ] Agregar reportes diarios, semanales y mensuales.
* [ ] Exportar reportes a Excel y PDF.
* [ ] Agregar descuentos y promociones.
* [ ] Implementar devolución de productos.
* [ ] Agregar múltiples cajas.
* [ ] Registrar qué empleado realizó cada venta.
* [ ] Mejorar la configuración de impresión de tickets.

---


