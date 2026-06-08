# ArExperience — Guía de Configuración

## 1. Paquetes a importar en Unity

### Firebase SDK
Descargar desde https://firebase.google.com/docs/unity/setup
Importar los unitypackages:
- FirebaseAuth.unitypackage
- FirebaseFirestore.unitypackage
- FirebaseStorage.unitypackage (opcional, para subir thumbnails)

Agregar `google-services.json` (Android) y `GoogleService-Info.plist` (iOS)
a la raíz de Assets/.

### Vuforia Engine
1. Window → Package Manager → Add package from git URL:
   `com.ptc.vuforia.engine` (requiere cuenta Vuforia Developer)
   O importar el .unitypackage descargado del portal Vuforia.
2. Agregar la Vuforia License Key en:
   Edit → Project Settings → Vuforia Configuration → App License Key

### Addressables
Window → Package Manager → buscar "Addressables" → Install

---

## 2. Configuración de Firestore

Crear las siguientes colecciones en Firebase Console:

### users
```
{
  userId: string,
  email: string,
  unlockedExperiences: string[]
}
```

### experiences
```
{
  id: string,
  name: string,
  description: string,
  thumbnailUrl: string,
  addressableKey: string,
  version: number
}
```

### codes
```
{
  code: string,        // ej: "SOLAR2026" — usar como Document ID
  experienceId: string,
  active: boolean
}
```

---

## 3. Configuración de Addressables

1. Window → Asset Management → Addressables → Groups
2. Crear un grupo por experiencia (ej: "SolarSystem")
3. Marcar el Prefab principal de la experiencia como Addressable
   con la misma key que guardas en Firestore (`addressableKey`)
4. En Build → New Build → Default Build Script para generar los AssetBundles
5. Subir los bundles generados a Firebase Storage o CDN
6. En Window → Asset Management → Addressables → Settings:
   - Remote Catalog: activar "Build Remote Catalog"
   - Remote Load Path: URL de tu CDN/Storage

---

## 4. Escenas necesarias

Crear las siguientes escenas en Assets/Scenes/:

| Escena | Contenido |
|--------|-----------|
| `BootstrapScene` | FirebaseManager, SessionManager, AppBootstrapper |
| `LoginScene` | LoginView, RegisterView |
| `MainMenuScene` | MainMenuView, RedeemCodeView, ExperienceLibraryView |
| `ARScene` | VuforiaManager, TrackingManager, ARSceneController, Cámara Vuforia |

Agregar todas en File → Build Settings → Scenes in Build (BootstrapScene primero).

---

## 5. Jerarquía de GameObjects recomendada

### BootstrapScene
```
[Bootstrap]
  └── AppManagers (DontDestroyOnLoad)
        ├── FirebaseManager
        ├── SessionManager
        ├── FirestoreService
        ├── ExperienceManager
        ├── AddressableDownloader
        ├── ExperienceLoader
        └── AppBootstrapper
```

### ARScene
```
[AR Root]
  ├── VuforiaManager
  ├── TrackingManager
  ├── ARCamera (con VuforiaBehaviour)
  ├── ImageTarget (con ObserverBehaviour)
  └── ARSceneController
      └── Canvas
            ├── ExperienceNameText
            └── BackButton
```

---

## 6. Estructura de una experiencia AR (AssetBundle)

Cada experiencia es un Prefab independiente con esta estructura interna:

```
SolarSystemExperience.prefab
  ├── ImageTarget (ObserverBehaviour + TargetHandler)
  │     └── ContentRoot
  │           ├── PlanetModels (con Animators)
  │           ├── AudioSource
  │           └── InfoPanel (Canvas en WorldSpace)
  └── [Scripts del prefab: TargetHandler.cs]
```

El Prefab completo se marca como Addressable con la key registrada en Firestore.
