using System.IO;
using System.Text;
using LLama;
using LLama.Common;
using LLama.Sampling;
using Whisper.net;

static class Models
{
    static string Model(string file) => Path.Combine(AppContext.BaseDirectory,"models",file);

    public static async Task<string> Listen(float[] audio)
    {
        using var factory = WhisperFactory.FromPath(Model("base.bin"));
        using var processor = factory.CreateBuilder().WithLanguage("tr").Build();
        var text = new StringBuilder();
        await foreach (var part in processor.ProcessAsync(audio))
            text.AppendLine(part.Text.Trim());
        return text.ToString();
    }

    public static async Task<string> Arrange(string source)
    {
        var sentences=Draft.Sentences(source);
        var config = new ModelParams(Model("qwen.gguf")) { ContextSize=4096, GpuLayerCount=0, Threads=3 };
        using var weights = LLamaWeights.LoadFromFile(config);
        var executor = new StatelessExecutor(weights, config);
        var prompt = """
        <|im_start|>system
        Her numaralı satır için tek kategori rakamı yaz. Sırayı koru.
        0 karışık veya belirsiz, 1 başvuru ve hikâye, 2 özgeçmiş, 3 ilaçlar, 4 alerji.
        Yalnız virgülle ayrılmış rakam döndür. Örnek: 1,2,3<|im_end|>
        <|im_start|>user
        """ + "\n" + string.Join("\n",sentences.Select((s,i)=>$"{i+1}) {s.Replace("<|","")}")) + "<|im_end|>\n<|im_start|>assistant\n<think>\n\n</think>\n";
        using (var context = weights.CreateContext(config))
            if (context.Tokenize(prompt,false,true).Length > 3200)
                throw new ArgumentException();
        var output = new StringBuilder();
        var options = new InferenceParams {
            MaxTokens=300, AntiPrompts=["<|im_end|>"],
            SamplingPipeline=new DefaultSamplingPipeline { Temperature=0.1f }
        };
        await foreach (var token in executor.InferAsync(prompt,options)) output.Append(token);
        return Draft.Render(sentences,output.ToString().Replace("<|im_end|>",""));
    }
}
