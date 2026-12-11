# Scripts de utilitários — Invisible Scars

## `install-android-sdk.sh`
Instala/configura o Android SDK necessário para gerar o pacote Android.

```bash
./scripts/install-android-sdk.sh
```

## `build-android.sh`
Gera o **AAB (Android App Bundle)** pronto para o Google Play em `dist/`.

```bash
./scripts/build-android.sh
```

## `lint.sh`
Executa o lint do Ren'Py no projeto para verificar imagens, scripts e telas.

```bash
./scripts/lint.sh
```

---

### Pré-requisitos
- Java JDK 21 (`openjdk-21`)
- Ren'Py SDK 8.6.2 em `~/apps/renpy-8.6.2-sdk`
- `RAPT_NO_TERMS=1` para aceitar termos automaticamente no build sem UI

### Notas
- O build produz um `.aab` (Play Bundle) em `dist/`.
- A keystore já está no repositório (`android.keystore`).
- Versão atual: `1.0.1` (`versionCode` 101), definida em `android.json` / `.android.json`.
