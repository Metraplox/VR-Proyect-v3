# ⚡ INICIO RÁPIDO - 3 Minutos

## 🎯 Lo que vas a hacer:
Agregar un teclado VR a la escena UserIdPrompt para que los usuarios puedan ingresar códigos en VR.

---

## ✅ PASO 1: Abrir Unity y la escena

1. Abre **Unity Hub**
2. Abre el proyecto **VRCuida_VR**
3. En Unity, ve a `Assets/Scenes/` y abre **UserIdPrompt.unity**

---

## ✅ PASO 2: Configurar automáticamente (RECOMENDADO)

### Opción A - Herramienta Automática:

1. En Unity, ve al menú superior
2. Click en: **`Tools`** → **`VR Setup`** → **`Configure VR Keyboard in Current Scene`**
3. Aparecerá un diálogo confirmando la configuración ✅
4. Click en **"Entendido"**

### Opción B - Manual (si la herramienta no funciona):

1. En la ventana **Hierarchy** (izquierda)
2. Click derecho en **Canvas** → **Create Empty**
3. Renombra el nuevo objeto a: **VRKeyboardContainer**
4. Con **VRKeyboardContainer** seleccionado:
   - En la ventana **Inspector** (derecha)
   - Click en **Add Component**
   - Escribe: **VRKeyboardGenerator**
   - Presiona Enter
5. Aún en el Inspector:
   - Encuentra el campo **Target Input Field**
   - Arrastra **UserIdInputField** (desde Hierarchy → Canvas → UserIdInputField)

---

## ✅ PASO 3: Probar el teclado

1. Presiona el botón **▶️ Play** (arriba en el centro)
2. Deberías ver el teclado generado automáticamente
3. Presiona **⏸️ Stop** para detener el juego

---

## ✅ PASO 4: Vincular con el controlador (IMPORTANTE)

1. **En modo Edit** (no en Play), ve a Hierarchy
2. Selecciona: **UserIdPromptManager**
3. En el Inspector, busca: **User Id Prompt Controller** component
4. Verás una sección nueva: **VR Keyboard (Optional)**
5. Busca en Hierarchy: **Canvas → VRKeyboardContainer → VRKeyboard_Panel**
6. **Arrastra** VRKeyboard_Panel al campo **Vr Keyboard** en el Inspector

---

## ✅ PASO 5: Guardar y compilar

1. Presiona **Ctrl + S** para guardar la escena
2. ¡Listo! El teclado está configurado

---

## 🎮 Probar en Meta Quest

### Para probar en el editor:
1. Presiona **▶️ Play**
2. Usa el mouse para clickear en los botones del teclado
3. Verifica que el texto se ingresa correctamente

### Para probar en Meta Quest:
1. Conecta tu Meta Quest al PC
2. Ve a **File → Build Settings**
3. Selecciona **Android** como plataforma
4. Click en **Switch Platform** (si no está ya seleccionado)
5. Click en **Build And Run**
6. Prueba con los controladores en VR

---

## 🔍 Verificar que todo funciona

En Unity, ve a: **`Tools → VR Setup → Validate VR Keyboard Setup`**

Verás un reporte indicando si todo está correcto ✅ o si falta algo ❌

---

## 🐛 ¿Algo no funciona?

| Problema | Solución Rápida |
|----------|-----------------|
| No veo el menú "Tools → VR Setup" | Verifica que el archivo `VRKeyboardSetupHelper.cs` esté en `Assets/Scripts/Editor/` |
| El teclado no aparece en Play | Asegúrate de que VRKeyboardGenerator está en un hijo de Canvas |
| Los botones no responden | Verifica que hay un EventSystem en la escena (debería existir ya) |
| El texto no se actualiza | Revisa que Target Input Field está asignado en VRKeyboardGenerator |

---

## 📚 ¿Necesitas más ayuda?

- **Instrucciones detalladas**: Abre `INSTRUCCIONES_TECLADO_VR.md`
- **Documentación completa**: Abre `RESUMEN_TECLADO_VR.md`
- **Este archivo**: `INICIO_RAPIDO.md`

---

## 🎉 ¡Eso es todo!

En solo 3 minutos, has configurado un **teclado VR completo y funcional** para tu proyecto de Meta Quest.

**El teclado permite**:
- ✅ Ingresar números 0-9
- ✅ Ingresar letras A-Z
- ✅ Máximo 4 caracteres
- ✅ Backspace para borrar
- ✅ Clear para limpiar todo
- ✅ OK para confirmar

**Compatible con**:
- ✅ Controladores Meta Quest
- ✅ Hand Tracking
- ✅ XR Interaction Toolkit

---

**¿Listo para probarlo?** Presiona Play y disfruta tu teclado VR! 🥽✨
