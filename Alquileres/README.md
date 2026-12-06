# ActividadBloque2 · Alquiler de vehículos

**Autor:** Carlos Buitrago Alcaraz  
**Variante B:** alquiler de coches y motos

Aplicación de consola en C# que permite consultar el catálogo, dar de alta vehículos, alquilarlos, devolverlos y consultar la recaudación. Al iniciar, el catálogo contiene dos coches y una moto. Los cambios se guardan en memoria durante la ejecución.

## Tarifas y validaciones

| Vehículo | Prefijo | Dato propio | Tarifa |
|---|---|---|---|
| Coche | `COC` | Entre 2 y 9 plazas | 40 €/día |
| Moto | `MOT` | Cilindrada mínima de 50 cc | 25 €/día, con un 10 % de descuento sobre el total desde 7 días |

El alquiler dura como mínimo un día. Por ejemplo, alquilar una moto durante 6 días cuesta 150,00 € y durante 7 días cuesta 157,50 €. Los códigos se generan con un contador compartido, como en `COC-001`, `MOT-002` y `COC-003`. Puedes introducirlos en mayúsculas o minúsculas.

## Proyectos

| Proyecto | Contenido |
|---|---|
| `Alquileres` | Librería con `Recurso`, `Coche`, `Moto`, `Catalogo` y la excepción `RecursoNoDisponibleException`. Aquí se validan los datos y se calculan los precios. |
| `Mostrador` | Programa de consola que lee los datos, llama a la librería y muestra los resultados. |
| `Alquileres.Pruebas` | Pruebas xUnit de tarifas, validaciones, alquileres, devoluciones y catálogo. |

## Ejecutar en local

Necesitas el SDK de .NET 10. Abre `ActividadBloque2.sln` en Rider y ejecuta el proyecto `Mostrador`. También puedes usar la terminal desde la raíz del repositorio:

```bash
dotnet run --project Mostrador/Mostrador.csproj
```

| Opción | Acción |
|---|---|
| `1` | Ver el catálogo, las tarifas y la disponibilidad. |
| `2` | Dar de alta un coche (`C`) o una moto (`M`). |
| `3` | Alquilar un vehículo indicando su código y el número de días. |
| `4` | Devolver un vehículo indicando su código. |
| `5` | Ver los totales por estado y tipo, y el importe recaudado. |
| `0` | Salir del programa. |

Para probar el descuento, elige `3`, introduce `mot-002` y escribe `7`. Luego elige `5` para comprobar los 157,50 € recaudados. Si devuelves la moto con la opción `4`, volverá a estar disponible y la recaudación seguirá siendo la misma.

## Ejecutar las pruebas

Desde la raíz del repositorio:

```bash
dotnet test Alquileres.Pruebas/Alquileres.Pruebas.csproj
```

También puedes ejecutarlas desde el explorador de pruebas de Rider. Las pruebas comprueban, entre otros casos, el descuento a partir de 7 días y que un alquiler rechazado conserva la disponibilidad y la recaudación.

## Ejecutar con Docker

Con Docker instalado, ejecuta la imagen publicada:

```bash
docker run -it --rm TU_USUARIO_DOCKERHUB/alquiler-bloque2:1.0
```

Sustituye `TU_USUARIO_DOCKERHUB` por el usuario con el que se publique la imagen. Si quieres construirla en local, ejecuta estos comandos desde la carpeta que contiene el `Dockerfile`:

```bash
docker build -t alquiler-bloque2:1.0 .
docker run -it --rm alquiler-bloque2:1.0
```

## Respuestas y evidencias

Las preguntas de la actividad y las capturas se recogen en [respuestas.md](respuestas.md).
