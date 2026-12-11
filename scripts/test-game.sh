#!/usr/bin/env bash
# =============================================================================
# Suíte de testes do Invisible Scars
#
# Verifica:
#   1. Lint do Ren'Py (scripts, imagens, telas)
#   2. Existencia de todos os assets declarados
#   3. APK assinado em dist/
#   4. Instalação e execução no dispositivo Android conectado (se houver)
#
# Uso:
#   ./scripts/test-game.sh [--device]
# =============================================================================
set -uo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$PROJECT_DIR"

FAILURES=0

pass() { echo "  [PASS] $1"; }
fail() { echo "  [FAIL] $1"; FAILURES=$((FAILURES + 1)); }
info() { echo "  [INFO] $1"; }

echo "============================================"
echo "  Testes: Invisible Scars v1.0.1"
echo "============================================"
echo ""

# -------------------------------------------------
# 1. Lint do Ren'Py
# -------------------------------------------------
echo "1. Lint do Ren'Py"
RENPY="${RENPY:-$HOME/bin/renpy}"
if [ -x "$RENPY" ]; then
  "$RENPY" "$PROJECT_DIR" lint > /tmp/test-lint.log 2>&1
  lint_exit=$?
  if [ $lint_exit -eq 0 ]; then
    pass "lint concluído com sucesso (exit 0)"
  else
    fail "lint falhou (exit $lint_exit)"
    tail -20 /tmp/test-lint.log
  fi
else
  fail "renpy não encontrado em $RENPY"
fi
echo ""

# -------------------------------------------------
# 2. Verificação de assets
# -------------------------------------------------
echo "2. Verificação de assets declarados"
if [ -x "./scripts/check-assets.sh" ]; then
  if ./scripts/check-assets.sh > /tmp/test-assets.log 2>&1; then
    pass "todos os assets declarados existem"
  else
    fail "assets ausentes (veja /tmp/test-assets.log)"
    cat /tmp/test-assets.log
  fi
else
  fail "scripts/check-assets.sh não encontrado"
fi
echo ""

# -------------------------------------------------
# 3. APK assinado
# -------------------------------------------------
echo "3. APK assinado em dist/"
APK=$(ls dist/com.lu4nn3ry.invisiblescars-*.apk 2>/dev/null | head -1)
AAB=$(ls dist/com.lu4nn3ry.invisiblescars-*.aab 2>/dev/null | head -1)
if [ -n "$APK" ]; then
  pass "APK encontrado: $APK ($(du -h "$APK" | awk '{print $1}'))"
  if jarsigner -verify -verbose "$APK" 2>/dev/null | grep -q "jar verified"; then
    pass "APK está assinado"
  else
    info "APK não pôde ser verificado como assinado (jarsigner)"
  fi
elif [ -n "$AAB" ]; then
  pass "AAB encontrado: $AAB ($(du -h "$AAB" | awk '{print $1}'))"
  info "Para instalar no dispositivo, gere um APK: ./scripts/build-android.sh (sem --bundle)"
else
  fail "nenhum APK/AAB encontrado em dist/"
fi
echo ""

# -------------------------------------------------
# 4. Cobertura de backgrounds (nenhuma cena sem cenario)
# -------------------------------------------------
echo "4. Cobertura de backgrounds (nenhuma cena sem cenario)"
if [ -x "./scripts/check-bg-coverage.sh" ]; then
  if ./scripts/check-bg-coverage.sh > /tmp/test-bg-coverage.log 2>&1; then
    pass "todos backgrounds usados tem declaracao e arquivo fisico"
  else
    fail "falha na cobertura de backgrounds (veja /tmp/test-bg-coverage.log)"
    grep -E "\[FAIL\]" /tmp/test-bg-coverage.log || true
  fi
else
  fail "scripts/check-bg-coverage.sh nao encontrado"
fi
echo ""

# -------------------------------------------------
# 5. Cobertura de imagens/sprites (nada fica sem sprite)
# -------------------------------------------------
echo "5. Cobertura de imagens/sprites (nada fica sem sprite)"
if [ -x "./scripts/check-image-coverage.sh" ]; then
  if ./scripts/check-image-coverage.sh > /tmp/test-image-coverage.log 2>&1; then
    pass "todas imagens usadas tem declaracao e arquivo fisico"
  else
    fail "falha na cobertura de imagens (veja /tmp/test-image-coverage.log)"
    grep -E "\[FAIL\]" /tmp/test-image-coverage.log || true
  fi
else
  fail "scripts/check-image-coverage.sh nao encontrado"
fi
echo ""

# -------------------------------------------------
# 6. Dispositivo Android
# -------------------------------------------------
echo "6. Dispositivo Android (ADB)"
DEVICE=$(adb devices 2>/dev/null | grep -v "List of" | awk '$2=="device"{print $1; exit}')
if [ -n "$DEVICE" ]; then
  pass "dispositivo conectado: $DEVICE"

  # Verifica se o app está instalado
  if adb -s "$DEVICE" shell pm list packages 2>/dev/null | grep -q "com.lu4nn3ry.invisiblescars"; then
    pass "app instalado no dispositivo"
  else
    fail "app não instalado no dispositivo"
  fi

  # Verifica se o processo está rodando
  if adb -s "$DEVICE" shell ps 2>/dev/null | grep -q "com.lu4nn3ry.invisiblescars"; then
    pass "processo do jogo está ativo"
  else
    info "processo não está ativo (app pode não ter sido lançado)"
  fi

  # Captura screenshot
  echo ""
  info "Capturando screenshot do dispositivo..."
  adb -s "$DEVICE" exec-out screencap -p > /tmp/test-screenshot.png 2>/dev/null
  if [ -f /tmp/test-screenshot.png ] && [ -s /tmp/test-screenshot.png ]; then
    pass "snapshot salvo em /tmp/test-screenshot.png"
  else
    fail "falha ao capturar screenshot"
  fi
else
  info "nenhum dispositivo Android conectado via ADB"
fi
echo ""

# -------------------------------------------------
# Resultado
# -------------------------------------------------
echo "============================================"
if [ "$FAILURES" -eq 0 ]; then
  echo "  TODOS OS TESTES PASSARAM"
else
  echo "  $FAILURES FALHA(S) ENCONTRADA(S)"
fi
echo "============================================"

exit $FAILURES
