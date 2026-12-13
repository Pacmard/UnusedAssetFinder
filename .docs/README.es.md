# Unused Asset Finder

[English](../README.md) · [Русский](README.ru.md) · [日本語](README.ja.md) · [简体中文](README.zh-Hans.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · **Español** · [Português](README.pt.md)

*Esta es una traducción automática. Si difiere de la [versión en inglés](../README.md), vale la inglesa.*

> [!CAUTION]
> # ⚠️ HAZ UNA COPIA DE SEGURIDAD DE TU PROYECTO ANTES DE USARLO ⚠️
>
> Esta herramienta saca archivos de tu proyecto. Copia toda la carpeta del proyecto a un lugar seguro (o súbela al control de versiones) **antes** de eliminar nada con ella.

> [!WARNING]
> **Este proyecto se escribió con muchísima ayuda de IA** (Claude). El autor no responde de la calidad del código e hizo la herramienta únicamente para sus propias necesidades, así que no se garantiza el soporte.
>
> - **La IA escribió código y texto, nada más.** En este proyecto no hay modelos, texturas, imágenes ni ningún otro recurso generado.
> - **La herramienta en sí no usa IA y no envía nada a ninguna parte.** Se ejecuta por completo en tu ordenador y no hace peticiones de red; tus assets nunca salen de él.
> - **Las traducciones de la interfaz son automáticas** y no las han revisado hablantes nativos. Las correcciones son bienvenidas.
> - **Tus archivos no se borran sin más.** Por defecto, lo que eliminas se mueve a una carpeta de copias junto a `Assets` y se puede devolver desde el menú *Copias de seguridad…*; los dos informes no cambian nada. Aun así, úsala bajo tu propia responsabilidad y conserva una copia de seguridad del proyecto.
> - **Es gratuita y lo seguirá siendo.** El autor nunca cobrará por esta herramienta, y la licencia impide que otra persona la cierre y la venda: consulta [Licencia](#licencia).
> - Este aviso está arriba del todo a propósito: si evitas los proyectos hechos con IA, este es el momento de decidir que este no es para ti.

Herramientas de editor para limpiar proyectos de Unity en los que se han acumulado assets importados (paquetes de Booth, bibliotecas de shaders, versiones antiguas de avatares):

- **Unused Assets** — encuentra archivos de assets que nada usa y los saca del proyecto a una carpeta de copias desde la que se pueden restaurar;
- **Duplicate Files** — muestra los archivos con contenido idéntico;
- **Texture Report** — muestra qué texturas ocupan más memoria de vídeo y más espacio en disco.

Funciona en Unity **2022.3** (VRChat) y **Unity 6**. No depende de VRChat SDK, VRCFury ni Modular Avatar: sus componentes se leen como cualquier otro.

Idiomas de la interfaz: English, Русский, 日本語, 简体中文, 한국어, Deutsch, Español, Português. El idioma sigue al del sistema; el desplegable de la parte superior de cada ventana lo cambia.

## Instalación

**VRChat Creator Companion.** Abre <https://pacmard.github.io/UnusedAssetFinder/> y pulsa *Add to VRChat Creator Companion*, o añade el repositorio a mano en VCC (Settings → Packages → Add Repository):

```
https://pacmard.github.io/UnusedAssetFinder/index.json
```

Después añade **Unused Asset Finder** al proyecto en *Manage Project*.

**Package Manager, URL de git.** Window → Package Manager → **+** → *Add package from git URL…*

```
https://github.com/Pacmard/UnusedAssetFinder.git
```

**Unitypackage.** Descarga `com.pacmard.unused-asset-finder-<versión>.unitypackage` de la [última versión publicada](https://github.com/Pacmard/UnusedAssetFinder/releases/latest) y ábrelo (o Assets → Import Package → Custom Package…). Se instala en `Assets/UnusedAssetFinder`; importar una versión más nueva sustituye a la anterior.

**Manual.** Copia la carpeta `Editor` en cualquier lugar dentro de `Assets`.

Usa una sola forma de instalación, no dos a la vez: dos copias de la herramienta en un proyecto chocan entre sí.

Las tres herramientas están en `Tools → Unused Asset Finder`.

## Unused Assets — assets sin usar

`Tools → Unused Asset Finder → Unused Assets`

Muestra los archivos de assets que nada en el proyecto usa y saca del proyecto los que selecciones.

Un asset cuenta como **usado** cuando se puede llegar a él desde:

- cualquier escena dentro de `Assets` — objetos, componentes (incluidos los campos ocultos y los componentes de terceros), materiales y las texturas que conservan de shaders usados antes, texturas por defecto de los shaders, controladores de animación, capas sincronizadas, controladores override, clips que cambian materiales, ScriptableObjects, instancias de prefabs y los prefabs de los que proceden, iluminación precalculada;
- los ajustes del proyecto — iconos, logotipos de la pantalla de inicio, cursor, assets del render pipeline, assets precargados;
- un asset en una carpeta `Resources` o uno asignado a un AssetBundle;
- cualquier prefab, esté colocado en una escena o no (opción, activada por defecto);
- texto: un campo que contiene el GUID de un asset o su ruta (`Assets/…`), también dentro de un texto más largo como JSON. Así es como Addressables y muchas herramientas hacen referencia a los assets;
- los ajustes de Addressables (`Assets/AddressableAssetsData`): cada entrada de cada grupo, incluidas carpetas enteras.

Por defecto revisa materiales y texturas; los modelos, mallas, animaciones (clips, controladores, máscaras de avatar), el audio y los prefabs se pueden activar en los ajustes.

**No se rastrean:** las referencias hechas desde código (`Resources.Load("name")`, rutas construidas en tiempo de ejecución). Pon esas carpetas en la lista de exclusión.

### Cómo se usa

1. Añade a *Carpetas excluidas* las carpetas que nunca deben tocarse (bibliotecas de shaders, por ejemplo).
2. **Analizar proyecto**. Antes se ofrece guardar las escenas sin guardar; el análisis abre cada escena y después vuelve a dejar abiertas las que lo estaban.
3. Revisa la lista — por tipo o **Por carpeta**, que muestra qué parte de cada carpeta no se usa («ningún archivo revisado está en uso (214)» es lo habitual en un paquete de Booth abandonado). **Más grandes primero** ordena por tamaño de archivo.

   Los conjuntos importados vienen con prefabs, y esos prefabs mantienen «usados» los materiales y las texturas del conjunto aunque no esté puesto en ningún avatar. Tras un análisis, la ventana dice cuántos archivos, y cuánto espacio en disco, **solo los necesitan prefabs que no están colocados en ninguna escena**. **Mostrarlos también** los añade a la lista sin volver a analizar (esto desactiva la opción de los prefabs). Los prefabs en sí se quedan; si eliminas lo que usan, se quedarán sin materiales, así que hazlo con los conjuntos que ya no quieras.
4. Marca lo que deba irse. *Seleccionar todo* se salta el grupo **Puede que los usen scripts** (assets en `Resources`, `Editor`, `Gizmos`, `Editor Default Resources`); márcalos a mano si estás seguro.
5. **Mover lo seleccionado a la carpeta de copias**.

¿Te preguntas por qué algo *no* está en la lista? Arrástralo a **¿Por qué se usa?** para ver la cadena de referencias que lo retiene.

**Exportar** copia la lista al portapapeles o la guarda como CSV.

### Seguridad

- Los archivos eliminados se mueven a `UnusedAssets_Backup/<fecha>/`, junto a `Assets`, con su estructura de carpetas y sus archivos `.meta`. **Copias de seguridad…** muestra las copias con su tamaño; *Restaurar* devuelve una a su sitio — los GUID se conservan, así que todas las referencias vuelven a funcionar. Añade la carpeta a `.gitignore` si el proyecto está bajo control de versiones. (También se puede usar la Papelera en su lugar.)
- Las copias ocupan espacio en disco hasta que las borras: **Copias de seguridad… → Eliminar definitivamente…**, o *Eliminar todas las copias de seguridad*. La ventana te avisa cuando llegan a 1 GB.
- La eliminación se desactiva cuando no se pudo analizar una escena (archivo dañado, conflicto de fusión sin resolver), cuando se canceló el análisis y cuando el proyecto ha cambiado desde el análisis.
- Los componentes con un **script que falta** no se pueden leer, así que lo que solo ellos referencian parece sin usar. Normalmente significa que VRChat SDK / VRCFury / Modular Avatar no está instalado en el proyecto. La herramienta avisa y pide una confirmación explícita antes de eliminar.

### Recuperar el espacio en disco

Unity conserva las cachés de importación de los assets eliminados en `Library/Artifacts` hasta que el editor se reinicia. **Limpiar caché de importación…** reinicia el editor para que las descarte o (Windows) borra toda la caché y deja que Unity vuelva a importar el proyecto.

## Duplicate Files — archivos duplicados

`Tools → Unused Asset Finder → Duplicate Files`

Muestra los archivos dentro de `Assets` cuyo contenido es idéntico byte a byte — la misma textura incluida en varios paquetes, por ejemplo — junto con el espacio que ocupan las copias de más. Los conjuntos cuyas copias se importan con ajustes distintos aparecen marcados.

Es un informe y no cambia nada. Las copias que nada usa aparecen en *Unused Assets* y se pueden quitar allí. Para deshacerte de una copia que está en uso, primero haz que lo que la usa apunte a otra copia.

## Texture Report — informe de texturas

`Tools → Unused Asset Finder → Texture Report`

Muestra las texturas según la memoria de vídeo que ocupan tal como están importadas para la plataforma de compilación actual, con tamaño, formato, mipmaps y el tamaño de la imagen de origen; las texturas sin comprimir aparecen marcadas. *Solo usadas* oculta las texturas que nada usa (esas las quita *Unused Assets*).

Es un informe y no cambia nada. La memoria de vídeo es una estimación a partir del tamaño y el formato importados.

## Problemas conocidos

- Unity 6 puede escribir de vez en cuando `Assertion failed on expression: '!(o->TestHideFlag(Object::kDontSaveInEditor) …'` en la consola mientras una ventana dibuja texto en un idioma no latino. Viene de la caché de fuentes del propio editor y es inofensivo.

## Desarrollo

Las pruebas EditMode están en `Tests/Editor`. Para ejecutarlas, añade el paquete a un proyecto e inclúyelo en `testables` en `Packages/manifest.json`:

```json
{
  "dependencies": { "com.unity.test-framework": "1.1.33" },
  "testables": ["com.pacmard.unused-asset-finder"]
}
```

Crean datos temporales en `Assets/__UnusedAssetFinderTests*` y los eliminan al terminar.

El texto de la interfaz está escrito en inglés en el código (`L.T("…")`); los demás idiomas están en `Editor/Localization/Translations*.cs`. Una prueba falla cuando un texto no tiene traducción.

Las traducciones de este README están en `.docs` (una carpeta que Unity no importa). Son automáticas; cuando cambia el README en inglés, hay que actualizarlas a mano.

**Publicar una versión.** Sube `version` en `package.json`, haz push y después ejecuta el workflow *Release* (Actions → Release → Run workflow) o publica una versión en la página Releases con la versión como etiqueta (`0.3.1` o `v0.3.1`). En ambos casos el workflow construye el zip del paquete y el `.unitypackage`, los adjunta a la versión y vuelve a publicar el listado de VCC en GitHub Pages. Pages hay que configurarlo una vez: Settings → Pages → Source: *GitHub Actions* (no *Deploy from a branch*).

## Licencia

Copyright (C) 2026 Pacmard

Este programa es software libre: puedes redistribuirlo y/o modificarlo bajo los términos de la [GNU General Public License](../LICENSE.txt) publicada por la Free Software Foundation, ya sea la versión 3 de la licencia o (a tu elección) cualquier versión posterior.

**Permiso adicional según la sección 7 de la GNU GPL versión 3.** Solo tiene validez el texto en inglés de este permiso:

> **Additional permission under GNU GPL version 3 section 7.** If you modify this Program, or any covered work, by linking or combining it with the Unity Editor or the Unity Engine, or with the libraries and packages that Unity Technologies distributes with them (or modified versions of those), containing parts covered by the terms of their own licenses, the licensors of this Program grant you additional permission to convey the resulting work. This permission covers only those parts: the Program itself and every work based on it stay under the GNU General Public License.

En resumen: el programa se puede combinar con Unity Editor, Unity Engine y las bibliotecas y paquetes que Unity Technologies distribuye con ellos, y el resultado se puede distribuir. El permiso solo afecta a esas partes: el programa en sí y toda obra basada en él siguen bajo la GNU General Public License.

El resto del software del mismo proyecto de Unity que ni contiene código de este programa ni es usado por él — el VRChat SDK, otras herramientas, tus assets — es una obra independiente, y esta licencia no se le aplica.

En pocas palabras: puedes usarlo, modificarlo y compartirlo, pero quien lo distribuya, o distribuya una versión basada en él — gratis o por dinero —, tiene que entregar el código fuente completo bajo esta misma licencia.

**Por qué la GPL y no una licencia de dominio público como la Unlicense.** Una licencia de dominio público permitiría a cualquiera tomar este código, cerrar el código fuente y vender el resultado como producto propio. La GPL lo impide: todo fork que se publique tiene que seguir siendo de código abierto en los mismos términos, de modo que lo que se construya sobre esta herramienta sigue disponible para todos.

**El autor nunca cobrará por esta herramienta.** Aquí es gratuita y lo seguirá siendo. Si ves que se vende en algún sitio, no es el autor — y el vendedor te sigue debiendo el código fuente completo según la GPL.

Este programa se distribuye con la esperanza de que sea útil, pero SIN NINGUNA GARANTÍA; ni siquiera la garantía implícita de COMERCIABILIDAD o de IDONEIDAD PARA UN FIN DETERMINADO. Consulta la GNU General Public License para más detalles.
