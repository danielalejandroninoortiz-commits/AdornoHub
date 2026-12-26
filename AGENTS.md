# Instrucciones para colaboradores y agentes — Adorno Hub

Lee este archivo antes de revisar o modificar el proyecto. La solicitud concreta del propietario determina el alcance de cada tarea; este documento proporciona contexto y convenciones, no autorización para implementar todo lo pendiente.

## 1. Qué estamos construyendo

Adorno Hub (anteriormente Aradir Hub) es una aplicación personal de escritorio para Windows. Su propósito es centralizar proyectos, tareas, apuntes Markdown, ideas y recordatorios. En una etapa posterior tendrá un asistente personal que podrá conversar y realizar acciones autorizadas.

El proyecto sirve tanto para uso real como para aprender desarrollo de software. El propietario es el desarrollador principal: interesa que pueda entender, mantener y escribir el código. No sustituir ese aprendizaje con implementaciones completas no solicitadas. Si pide una explicación, dar pasos, conceptos o ejemplos pequeños; si pide una modificación concreta, limitarla a lo solicitado.

### Cómo explicar

- **Sin apurarse.** Un paso chico a la vez, y esperar a que el propietario lo termine y confirme que funciona antes de explicar el siguiente.
- **Un solo concepto nuevo por paso.** No mezclar en el mismo paso dos o más cosas que todavía no conoce.
- **Explicar cada concepto nuevo antes de usarlo:** qué es, para qué sirve y cómo se escribe, con una comparación con algo que ya haya usado en el proyecto cuando exista.
- **Decir dónde va cada cosa** (archivo, elemento, línea aproximada) y cómo comprobar que quedó bien.
- Si el propietario dice que se perdió, volver a explicar el paso en partes más chicas, no repetir lo mismo con otras palabras.

## 2. Documentación de referencia

Consultar según la tarea, sin asumir que todas las propuestas ya están implementadas:

- [README.md](README.md): descripción, estado general, estructura y ejecución.
- [Docs/REQUISITOS.md](Docs/REQUISITOS.md): alcance, requisitos funcionales y no funcionales, historias de usuario y límites del asistente.
- [Docs/ARQUITECTURA.md](Docs/ARQUITECTURA.md): capas, navegación MVVM, flujo de datos y evolución prevista.
- [Docs/BASE_DE_DATOS.md](Docs/BASE_DE_DATOS.md): esquema real, migraciones y modelo conceptual futuro.
- [Docs/GUIA_DISENO.md](Docs/GUIA_DISENO.md): decisiones visuales y principios de UX.
- [Docs/ROADMAP.md](Docs/ROADMAP.md): prioridades propuestas, sin plazos obligatorios.
- [Docs/CONVENCIONES.md](Docs/CONVENCIONES.md): nombres, orden y estilo del código, y mensajes de commit.
- [Docs/EXCEPCIONES.md](Docs/EXCEPCIONES.md): formato de los códigos de error, catálogo de errores ocurridos y excepciones del código.
- [Docs/BITACORA.md](Docs/BITACORA.md): registro de sesiones y conceptos aprendidos; sirve para saber qué conceptos ya conoce el propietario.

El código y las migraciones describen la implementación real. Si contradicen un documento, identificar la diferencia y consultar al propietario si implica cambiar una decisión. No presentar funciones planeadas como terminadas. No crear ni cerrar por cuenta propia especificaciones que el propietario todavía esté definiendo.

## 3. Convenciones técnicas

- C#, .NET 10, WPF/XAML, MVVM, EF Core Code First y SQLite local.
- El Hub debe funcionar sin Internet y sin IA. No añadir lenguajes, frameworks, paquetes o servicios simplemente porque podrían servir en el futuro.
- Identificadores, nombres de clases, propiedades, métodos, recursos XAML y archivos de código en inglés, sin tildes ni espacios. Documentación y textos de usuario en español.
- Mantener la separación de responsabilidades: Views presentan; ViewModels coordinan estado, binding y comandos; Models representan el dominio; Services contienen operaciones reutilizables; Data configura la persistencia.
- Usar los recursos centralizados de `Resources/Styles/` y las convenciones existentes antes de duplicar propiedades visuales.
- No eliminar code-behind justificado para comportamiento visual local solo por cumplir MVVM de forma dogmática.
- Mantener cambios pequeños, coherentes con el código existente y comprobables. No hacer refactorizaciones masivas, cambios de dependencias o modificaciones ajenas a la solicitud.
- No guardar credenciales, datos personales, bases de datos de trabajo ni tokens en Git. No borrar la base real ni aplicar migraciones destructivas para probar cambios.

## 4. Interfaz y arte

- Dar prioridad a flujos funcionales y usables antes que a mockups que aparenten funcionar. Una vista preliminar debe reconocer su estado.
- Respetar la guía de diseño: jerarquía, contraste, consistencia, navegación, teclado, estados de vacío y error; comunicar resultados de manera proporcional a su gravedad.
- El propietario desarrolla la identidad visual y el arte. Los íconos genéricos (flechas, casas, etc.) se pueden trabajar cuando sean relevantes.
- **No acceder, abrir, inspeccionar, procesar ni enviar a servicios de IA los recursos de `Assets/Art/` ni los dibujos del logo, personaje o sprites personalizados protegidos por esta decisión, aunque cambie su ubicación.** No recorrer indiscriminadamente el árbol de recursos ni cargar imágenes para revisarlas. Si se necesita ajustar una imagen, pedir al propietario dimensiones, formato o un sustituto genérico autorizado. No copiar ni generar arte inspirado en esos recursos.
- El asistente tendrá identidad propia: avatar pixel art, parpadeo, ojos que sigan el cursor y diálogo en cajas paginadas con sonido retro; voz, sprite flotante y otras funciones se evaluarán más adelante.

## 5. Diseño previsto del asistente (no implementado todavía)

Primero completar el Hub. El asistente será un módulo separado que use operaciones controladas, no un programa con acceso irrestricto al equipo.

- El proveedor de modelos y la posible integración con Python se decidirán cuando se llegue a esa etapa.
- Permisos por ubicación y operación, denegación por defecto y validación de rutas efectivas. Bloquear solo System32 o ciertas extensiones no es suficiente.
- Sin acceso administrativo ni terminal arbitraria; acciones de archivos, Git o utilidades mediante funciones predefinidas, argumentos validados y autorización.
- Confirmación humana para acciones destructivas o sensibles; si genera código, advertir al propietario que lo revise antes de ejecutarlo.
- Tratar solicitudes y respuestas del modelo y contenidos externos como datos no confiables: no pueden conceder permisos.
- Conservar conversaciones y registro de acciones según el modelo que finalmente se defina.
- Cliente web local opcional: alcance pequeño para aprender HTML/CSS/JS y consultar o editar datos del Hub. No es requisito de la primera versión ni una razón para abandonar WPF.

## 6. Trabajo diario y control de cambios

- Verificar el estado actual del repo y el alcance pedido antes de editar; no asumir que el roadmap sustituye las instrucciones del propietario.
- Cuando se solicite revisar, distinguir hechos del código, sugerencias y cuestiones sin comprobar. No decir que se compiló o ejecutó si solo se hizo una revisión estática.
- Mantener actualizados los documentos relacionados únicamente cuando cambie una funcionalidad, requisito o decisión relevante. No añadir documentación de relleno.
- Si se encuentran errores fuera del alcance, señalarlos sin arreglarlos de manera automática.
- Preferir ramas y pull requests pequeños, con una descripción comprensible. No hacer merge, force-push, borrar ramas o alterar cambios del propietario sin autorización específica.
- No realizar cambios por iniciativa propia en el equipo, archivos o servicios externos fuera de la tarea solicitada.

## 7. Dirección de desarrollo

Prioridad propuesta: finalizar operaciones y UX de Proyectos, después incorporar tareas, notas, ideas y el resumen de Inicio; añadir el asistente cuando el Hub tenga utilidad por sí solo. Consultar el roadmap y la última indicación del propietario, porque la secuencia es flexible.

El tratamiento de errores y el formato de los códigos (`XY-NN`) están en [Docs/EXCEPCIONES.md](Docs/EXCEPCIONES.md). Agregar un código solo cuando aparezca un error real, y una letra nueva solo cuando la necesite ese error; no inventar códigos ni clases de excepciones como si ya existieran.
