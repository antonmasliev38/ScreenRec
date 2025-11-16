using Newtonsoft.Json;

namespace ScreenRecorder.Imgur
{
    class ImgurUploadResponse : ImgurResponse
    {
        [JsonProperty("data")]
        public ImgurData Data { get; set; }
    }
}
