# Requisitos de software — Adorno Hub

**Estado:** documento vivo, primera versión (2026-12-20), estados actualizados el 2026-12-30.

## 1. Propósito y alcance

Adorno Hub es una aplicación personal de escritorio para organizar información y actividades. El Hub es el producto principal; el asistente de IA es una ampliación posterior, no una condición para utilizar las funciones locales.

Actor principal: el usuario del equipo (inicialmente el propio desarrollador). No se requieren cuentas múltiples, servidor remoto ni sincronización entre dispositivos en la primera versión.

Estados: **Implementado** = existe en el código actual; **Parcial** = existe una parte, prototipo o servicio sin interfaz; **Pendiente** = objetivo no implementado; **Opcional** = mejora a evaluar. La clasificación se basa en revisión del repositorio, no en pruebas de ejecución.

## 2. Requisitos funcionales

### Hub y navegación

| ID | Requisito | Estado |
|---|---|---|
| RF-01 | Navegar entre las secciones desde un menú lateral, indicando la sección activa. | Implementado |
| RF-02 | Plegar y desplegar el menú sin perder la posibilidad de navegar mediante íconos. | Implementado |
| RF-03 | Mostrar en Inicio un resumen de proyectos, tareas próximas, pendientes y accesos rápidos. | Pendiente |
| RF-04 | Crear y consultar proyectos con nombre obligatorio y descripción opcional. | Implementado |
| RF-05 | Editar nombre, descripción, estado, prioridad y fecha objetivo de un proyecto. | Parcial: falta la fecha objetivo |
| RF-06 | Eliminar proyectos con confirmación y actualizar el listado. | Implementado |
| RF-07 | Mostrar proyectos recientes primero y permitir búsqueda, orden y filtros por estado o prioridad. | Parcial: recientes primero y filtros por estado y prioridad; faltan búsqueda y orden |
| RF-08 | Crear, editar, completar y eliminar tareas, asociadas o no a proyectos según el modelo definitivo. | Pendiente |
| RF-09 | Mostrar fecha límite de una tarea y tiempo restante; distinguir vencidas, próximas y completadas. | Pendiente |
| RF-10 | Crear y editar apuntes en Markdown, guardar el texto y visualizar su formato. | Pendiente |
| RF-11 | Registrar, consultar, editar y eliminar ideas. | Pendiente |
| RF-12 | Crear recordatorios con fecha y hora y consultar los pendientes. | Pendiente |
| RF-13 | Guardar preferencias de la aplicación y permitir modificarlas desde Configuración. | Pendiente |
| RF-14 | Persistir los datos del Hub de forma local entre ejecuciones. | Parcial: proyectos |
| RF-15 | Informar del resultado de las operaciones y conservar los datos introducidos si falla el guardado. | Parcial |
| RF-16 | Ofrecer notificaciones de Windows para recordatorios o tareas próximas. | Opcional |

### Asistente y herramientas

| ID | Requisito | Estado |
|---|---|---|
| RF-17 | Enviar mensajes al asistente desde su interfaz y visualizar respuestas. | Parcial: respuesta fija de prueba |
| RF-18 | Integrar un proveedor de IA y presentar sus respuestas sin bloquear la interfaz. | Pendiente |
| RF-19 | Conservar conversaciones y mensajes entre sesiones, con posibilidad de consultar y borrar el historial. | Pendiente |
| RF-20 | Permitir que el asistente consulte y gestione contenido del Hub mediante operaciones autorizadas. | Pendiente |
| RF-21 | Abrir archivos y aplicaciones permitidos por el usuario. | Pendiente |
| RF-22 | Crear, renombrar y eliminar archivos solo en ubicaciones autorizadas, con confirmación previa de las eliminaciones. | Pendiente |
| RF-23 | Registrar acciones del asistente y su resultado, incluidas las denegadas. | Pendiente |
| RF-24 | Mostrar un avatar integrado con parpadeo, seguimiento del cursor y diálogo en cajas de texto con sonido retro. | Pendiente |
| RF-25 | Mostrar un sprite pequeño en el escritorio que permita acceder al asistente. | Opcional |
| RF-26 | Consultar el estado de repositorios Git y realizar operaciones autorizadas como pull o push, con confirmación cuando cambien datos. | Opcional |
| RF-27 | Ejecutar herramientas predefinidas para tareas repetitivas, por ejemplo limpiar temporales aptos para eliminación o cerrar aplicaciones seleccionadas. | Opcional |
| RF-28 | Ofrecer entrada de voz y/o TTS como alternativa al diálogo escrito. | Opcional |
| RF-29 | Permitir el arranque automático con Windows, configurable por el usuario. | Opcional |
| RF-30 | Ofrecer un cliente web local sencillo para consultar y editar parte del Hub. | Opcional |

## 3. Requisitos no funcionales

Son criterios objetivo; no equivalen a resultados medidos.

| ID | Requisito | Criterio de verificación previsto |
|---|---|---|
| RNF-01 | Compatibilidad con el equipo Windows 11 del desarrollador. | Compilar, abrir y utilizar el Hub en ese equipo. |
| RNF-02 | Independencia de servicios externos para el Hub. | Crear, consultar y editar datos locales sin Internet ni IA. |
| RNF-03 | Rendimiento adecuado al equipo de referencia (8 GB de RAM inicialmente), sin bloquear la interfaz durante operaciones lentas. | Medir memoria y respuesta en uso normal; fijar umbrales tras obtener una línea base. |
| RNF-04 | Mantenibilidad mediante MVVM, servicios, módulos y nombres de código en inglés. | Las reglas de negocio no se duplican en el XAML o code-behind. |
| RNF-05 | Interfaz consistente con la guía de diseño, en español, legible y con estados de foco, error, vacío y carga. | Revisar navegación, teclado, contraste y tamaños de ventana. |
| RNF-06 | Integridad y persistencia de datos mediante SQLite y migraciones versionadas. | Los datos guardados sobreviven al cierre y a una migración probada. |
| RNF-07 | Recuperación ante fallos: mostrar una explicación útil, evitar pérdidas y no cerrar inesperadamente ante fallos recuperables. | Simular fallos de lectura y escritura usando una base de pruebas. |
| RNF-08 | Seguridad por defecto: permisos mínimos y denegación de acciones fuera del alcance autorizado. | Probar rutas fuera de la lista permitida, operaciones sensibles y solicitudes inválidas. |
| RNF-09 | Privacidad: credenciales fuera del repo y envío a servicios externos únicamente de información necesaria y autorizada. | Revisar configuración, solicitudes al proveedor y registros. |
| RNF-10 | Instalación y uso como aplicación de escritorio sin depender del IDE. | Probar un paquete publicado en Windows. |

## 4. Restricciones del asistente

Estas reglas son requisitos de diseño, no protecciones ya implementadas:

- Denegar por defecto el acceso a archivos y limitarlo a ubicaciones expresamente autorizadas; validar la ruta efectiva, enlaces y permisos por operación.
- No conceder privilegios de administrador, acceso a directorios protegidos del sistema ni una terminal arbitraria controlada por el modelo.
- No permitir la ejecución directa de archivos o bibliotecas potencialmente ejecutables, incluidos `.bat`, `.cmd` y `.dll`. La lista de extensiones por sí sola no constituye un aislamiento.
- Presentar el archivo generado y advertir al usuario que revise su código antes de ejecutarlo. El asistente no debe ejecutarlo automáticamente.
- Exigir confirmación humana para eliminación, sobrescritura u operaciones externas o destructivas, mostrando qué cambiará.
- Para Git y automatizaciones, usar acciones predefinidas, argumentos validados y únicamente repositorios o ubicaciones autorizados.
- Las respuestas del modelo, archivos y otros contenidos externos se consideran datos no confiables: no pueden otorgar permisos ni saltarse confirmaciones.
- La cancelación no debe producir cambios; los resultados deben indicar si la operación se realizó, falló o fue rechazada.

## 5. Historias de usuario

| ID | Historia | Criterio de aceptación |
|---|---|---|
| HU-01 | Como usuario, quiero registrar un proyecto para recordar en qué estoy trabajando. | Con un nombre válido se guarda, aparece al inicio del listado y sigue disponible tras reiniciar. |
| HU-02 | Como usuario, quiero corregir o eliminar proyectos para mantener mi información actualizada. | Puedo editar atributos y cancelar una eliminación sin perder datos. |
| HU-03 | Como usuario, quiero consultar mis pendientes y fechas límite para decidir qué hacer primero. | Veo tareas, fechas y tiempo restante, distinguiendo vencidas de completadas. |
| HU-04 | Como usuario, quiero escribir apuntes Markdown para guardar información estructurada. | Puedo editar, visualizar y recuperar su contenido tras cerrar la app. |
| HU-05 | Como usuario, quiero registrar ideas rápidamente para desarrollarlas después. | Puedo crear, volver a consultar y editar una idea sin pasos innecesarios. |
| HU-06 | Como usuario, quiero conversar con el asistente para solicitar ayuda y acciones. | Puedo enviar un mensaje, recibir una respuesta y recuperar el historial. |
| HU-07 | Como usuario, quiero autorizar solo ciertas acciones para conservar el control de mi equipo. | Una ruta no autorizada se rechaza y una eliminación necesita mi confirmación. |
| HU-08 | Como usuario, quiero saber qué pasó si algo falla para no perder trabajo. | Un fallo recuperable presenta un aviso y permite reintentar o cancelar. |

## 6. Fuera del alcance inicial

Aplicación móvil, sincronización remota, colaboración multiusuario, servidor público, control administrativo del equipo y ejecución de comandos arbitrarios. El cliente web, si se desarrolla, será una ampliación local; su alcance y seguridad se definirán antes de implementarlo.

Ver [Roadmap](ROADMAP.md), [Arquitectura](ARQUITECTURA.md) y [Guía de diseño](GUIA_DISENO.md).
