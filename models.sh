#!/usr/bin/env bash
set -eu
cd "$1"
mkdir -p models tessdata
fetch() {
 curl -fsSL --retry 2 "$1" -o "$2.part"
 test "$(wc -c < "$2.part")" -gt "$3"
 mv "$2.part" "$2"
}
for lang in tur eng; do
 fetch "https://raw.githubusercontent.com/tesseract-ocr/tessdata_fast/main/$lang.traineddata" "tessdata/$lang.traineddata" 500000
done
fetch https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-base.bin models/base.bin 140000000
fetch https://huggingface.co/unsloth/Qwen3-1.7B-GGUF/resolve/main/Qwen3-1.7B-Q4_K_M.gguf models/qwen.gguf 950000000
