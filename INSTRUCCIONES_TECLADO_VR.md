# Instrucciones para Configurar el Teclado VR en Unity

## Pasos para implementar el teclado VR en la escena UserIdPrompt:

### 1. Abrir la escena UserIdPrompt en Unity
- Navega a `Assets/Scenes/UserIdPrompt.unity`
- Abre la escena haciendo doble clic

### 2. Crear el GameObject para el teclado
1. En la Jerarquía, busca el GameObject `Canvas`
2. Haz clic derecho sobre `Canvas` → Create Empty
3. Renombra el nuevo GameObject a `VRKeyboardContainer`
4. Con `VRKeyboardContainer` seleccionado:
   - En el Inspector, haz clic en "Add Component"
   - Busca y añade el componente `VRKeyboardGenerator`
   - Arrastra el `UserIdInputField` (del Canvas) al campo `Target Input Field` en el Inspector

### 2.5. Conectar el teclado con el controlador (IMPORTANTE)
1. Selecciona el GameObject `UserIdPromptManager` en la Jerarquía
2. En el Inspector, encontrarás el componente `UserIdPromptController`
3. Observa que ahora hay una nueva sección llamada "VR Keyboard (Optional)"
4. Espera a que el juego ejecute al menos una vez para que se genere el teclado
5. Después de la primera ejecución:
   - En modo Edit, selecciona `UserIdPromptManager`
   - Arrastra el GameObject `VRKeyboard_Panel` (que se habrá creado dentro de VRKeyboardContainer) al campo `Vr Keyboard`

### 3. Posicionar el teclado
- Con `VRKeyboardContainer` seleccionado:
  - En RectTransform, establece:
    - Anchored Position: X=0, Y=0, Z=0
    - Width: 1200
    - Height: 800

### 4. Guardar la escena
- Presiona `Ctrl+S` o `File → Save`
- Ejecuta la escena (`Play`) para probar el teclado

### 5. Opcional: Ajustar colores y tamaño
En el componente `VRKeyboardGenerator` puedes ajustar:
- `Normal Color`: Color de los botones en estado normal
- `Hover Color`: Color cuando el usuario apunta al botón
- `Pressed Color`: Color cuando se presiona el botón

## Características del Teclado VR:

✅ **Diseño optimizado para VR**: Botones grandes y fáciles de presionar
✅ **Soporte completo**: Números (0-9) y letras (A-Z)
✅ **Display visual**: Muestra el código ingresado con formato ____
✅ **Botones especiales**:
   - `←` (Backspace): Borra el último carácter
   - `CLEAR`: Limpia todo el texto
   - `OK`: Confirma la entrada

✅ **Integración automática**: Se conecta directamente con el UserIdInputField existente
✅ **Límite de 4 caracteres**: Como requiere el sistema actual

## Scripts Creados:

1. **VRKeyboard.cs**: Lógica principal del teclado
   - Maneja la entrada de teclas
   - Controla el límite de caracteres
   - Actualiza el display y el input field

2. **VRKeyboardGenerator.cs**: Generador automático del teclado
   - Crea todos los botones programáticamente
   - Configura el diseño y los colores
   - Conecta los eventos

3. **VRKeyboardBuilder.cs**: Builder alternativo (opcional)
   - Útil si prefieres crear un prefab personalizado

## Solución de Problemas:

**Si el teclado no aparece:**
- Verifica que el script `VRKeyboardGenerator` esté adjunto al GameObject
- Asegúrate de que el `Canvas` esté en modo "World Space"
- Verifica que el campo `Target Input Field` esté asignado

**Si los botones no responden:**
- Verifica que haya un `EventSystem` en la escena (ya existe en UserIdPrompt)
- Comprueba que los colliders del XR Interactor estén activos

**Si el texto no se muestra:**
- Verifica que TextMeshPro esté importado en el proyecto
- Comprueba que el `UserIdInputField` esté correctamente asignado

## Mejoras Futuras Sugeridas:

1. Añadir sonidos de clic a los botones
2. Añadir feedback háptico en Meta Quest
3. Implementar animaciones de pulsación
4. Añadir modo de sugerencias/autocompletado
5. Soporte para cambio de idioma del teclado

---

**Nota**: El teclado se genera automáticamente al iniciar la escena. No necesitas crear manualmente cada botón.
