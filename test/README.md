# TooltipApp - Test Scripts

Esta carpeta contiene scripts de prueba para validar todas las funcionalidades del TooltipApp modernizado.

## Scripts Disponibles

### 1. Test_Positions.ahk
Prueba diferentes posiciones y tamaños de ventanas.

**Teclas:**
- `F1` - Ventana cuadrada en centro
- `F2` - Ventana rectangular horizontal
- `F3` - Ventana rectangular vertical
- `F4` - Ventanas en todas las esquinas (simultáneas)
- `F5` - Ventanas en esquinas (secuenciales)
- `F6` - Ventanas en misma posición (test overlap)
- `F7` - Ventana grande en centro
- `F8` - Cerrar todas las ventanas
- `F12` - Ayuda
- `ESC` - Salir

### 2. Test_Items.ahk
Prueba tooltips con listas de items.

**Teclas:**
- `F1` - Ventana grande con pestañas y lista
- `F2` - Listas A-Z en todas las esquinas
- `F3` - Mini píldoras secuenciales
- `F4` - Grid layout con 4 columnas
- `F5` - Items con colores personalizados
- `F8` - Cerrar todas las ventanas
- `F12` - Ayuda
- `ESC` - Salir

### 3. Test_Animations.ahk
Prueba diferentes tipos de animaciones.

**Teclas:**
- `F1` - Animación Fade
- `F2` - Animación Slide Up
- `F3` - Animación Slide Left
- `F4` - Animación Bounce
- `F5` - Múltiples animaciones simultáneas
- `F8` - Cerrar todas las ventanas
- `F12` - Ayuda
- `ESC` - Salir

## Requisitos

- AutoHotkey v2.0+
- TooltipApp compilado en `bin\Debug\net9.0-windows\TooltipApp.exe`

## Uso

1. Asegúrate de que TooltipApp esté compilado
2. Ejecuta cualquiera de los scripts de prueba
3. El script iniciará TooltipApp automáticamente si no está corriendo
4. Usa las teclas F1-F8 para ejecutar diferentes pruebas
5. Presiona F12 para ver la ayuda de cada script

## Notas

- Los scripts inician TooltipApp automáticamente
- Cada ventana tiene un ID único para evitar colisiones
- Las pruebas están diseñadas para validar:
  - Posicionamiento multi-monitor
  - Layouts (grid/list)
  - Animaciones con easing
  - Múltiples ventanas simultáneas
  - Colores y estilos personalizados
  - Timeouts y persistencia

## Validación

Estos scripts validan que:
- ✅ Las ventanas se posicionan correctamente en todas las esquinas
- ✅ Los layouts grid y list funcionan correctamente
- ✅ Las animaciones se ejecutan suavemente
- ✅ Múltiples ventanas pueden coexistir sin colapsar
- ✅ Los IDs únicos permiten control individual de cada ventana
- ✅ Los estilos personalizados se aplican correctamente
- ✅ El sistema es completamente flexible y dinámico
