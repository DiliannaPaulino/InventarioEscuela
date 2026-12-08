# InventarioEscuela


# Sistema de Inventario Escolar

## 1. Integrantes
- Dilianna Paulino


## 2. Descripción del proyecto

Este proyecto consiste en desarrollar un sistema de inventario utilizando C# y los principios de la Programación Orientada a Objetos (POO).

El programa permite registrar productos, consultar sus informaciones, realizar ventas y reabastecer las existencias, manteniendo un control de las cantidades disponibles.

Se utiliza una clase llamada `Producto` para representar cada artículo y controlar sus datos mediante atributos privados, propiedades y métodos.

## 3. Entrada de datos

El programa solicita al usuario los siguientes datos para registrar tres productos:

- Código del producto.
- Nombre del producto.
- Precio.
- Cantidad existente.


## 4. Procesamiento

El sistema utiliza los siguientes elementos:

- **Clase Producto:** representa cada producto del inventario.
- **Atributos privados:** almacenan el código, nombre, precio y existencia.
- **Constructor:** inicializa los productos y valida los datos recibidos.
- **Propiedades (get y set):** permiten consultar y modificar los atributos de manera controlada.
- **Método Vender():** permite disminuir la existencia cuando se realiza una venta válida.
- **Método Reabastecer():** permite aumentar la existencia de un producto.
- **Método MostrarInformacion():** presenta los datos de cada producto.

### Validaciones implementadas

- No se permiten campos vacíos.
- El precio debe ser mayor que cero.
- La existencia no puede ser negativa.
- La cantidad de venta debe ser mayor que cero.
- No se permite vender más unidades de las disponibles.
- La cantidad de reabastecimiento debe ser mayor que cero.


## 5. Salida de datos

El programa muestra:

- Información de los tres productos registrados.
- Precio y existencia de cada producto.
- Mensajes de confirmación de ventas.
- Mensajes de confirmación de reabastecimientos.
- Advertencias cuando se introducen datos incorrectos.
- Inventario actualizado después de las operaciones.

## 6. Tecnologías utilizadas

- Lenguaje de programación: C#.
- Entorno de desarrollo: Visual Studio Community.
- Paradigma: Programación Orientada a Objetos (POO).
- Aplicación: Consola de Windows.

## 7. Estructura del proyecto

- `Program.cs`: contiene el programa principal y la interacción con el usuario.
- `Producto.cs`: contiene la clase Producto, sus atributos, propiedades, constructor y métodos.

## 8. Prueba de Errores 

### Validacion en los nombres, NO permite nombres vacios. Pregunta de nuevo para que este sea ingresado.
<img width="277" height="152" alt="image" src="https://github.com/user-attachments/assets/6c910533-0bf1-4c45-93e4-cdb8d8987ffe" />


### Validación en el precio, NO permite precios negativos. Pregunta de nuevo para que este sea ingresado.
<img width="344" height="175" alt="image" src="https://github.com/user-attachments/assets/dd756c4b-7771-4911-8056-517b1b4037de" />


### Validación en la existencia , NO permite que sea negativa. Pregunta de nuevo para que esta sea ingresada.
<img width="443" height="197" alt="image" src="https://github.com/user-attachments/assets/38eb95ef-4600-432f-9c0e-f7b8fa3d8215" />



## 9. Conclusión

Esta actividad permitió poner en práctica los fundamentos de la Programación Orientada a Objetos en C#, comprendiendo el uso de clases, objetos, constructores, encapsulamiento, propiedades y métodos.

Además, permitió desarrollar validaciones para proteger la información y garantizar que las operaciones del inventario se realicen correctamente.

