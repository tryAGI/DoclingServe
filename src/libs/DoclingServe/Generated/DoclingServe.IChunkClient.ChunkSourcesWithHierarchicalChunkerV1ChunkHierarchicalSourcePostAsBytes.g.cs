#nullable enable

namespace DoclingServe
{
    public partial interface IChunkClient
    {
        /// <summary>
        /// Chunk Sources With Hierarchicalchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DoclingServe.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ChunkSourcesWithHierarchicalChunkerV1ChunkHierarchicalSourcePostAsBytesAsync(

            global::DoclingServe.HierarchicalChunkerOptionsDocumentsRequest request,
            global::DoclingServe.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Chunk Sources With Hierarchicalchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DoclingServe.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ChunkSourcesWithHierarchicalChunkerV1ChunkHierarchicalSourcePostAsBytesAsStreamAsync(

            global::DoclingServe.HierarchicalChunkerOptionsDocumentsRequest request,
            global::DoclingServe.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Chunk Sources With Hierarchicalchunker
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DoclingServe.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DoclingServe.AutoSDKHttpResponse<global::System.IO.Stream>> ChunkSourcesWithHierarchicalChunkerV1ChunkHierarchicalSourcePostAsBytesAsStreamAsResponseAsync(

            global::DoclingServe.HierarchicalChunkerOptionsDocumentsRequest request,
            global::DoclingServe.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Chunk Sources With Hierarchicalchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::DoclingServe.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ChunkSourcesWithHierarchicalChunkerV1ChunkHierarchicalSourcePostAsBytesWriteToAsync(

            global::DoclingServe.HierarchicalChunkerOptionsDocumentsRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::DoclingServe.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Chunk Sources With Hierarchicalchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DoclingServe.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DoclingServe.AutoSDKHttpResponse<byte[]>> ChunkSourcesWithHierarchicalChunkerV1ChunkHierarchicalSourcePostAsBytesAsResponseAsync(

            global::DoclingServe.HierarchicalChunkerOptionsDocumentsRequest request,
            global::DoclingServe.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Chunk Sources With Hierarchicalchunker
        /// </summary>
        /// <param name="convertOptions">
        /// Conversion options.<br/>
        /// Default Value: {"from_formats":["docx","pptx","html","image","pdf","asciidoc","md","csv","xlsx","xml_uspto","xml_jats","xml_xbrl","mets_gbs","json_docling","audio","vtt","latex"],"to_formats":["md"],"image_export_mode":"embedded","do_ocr":true,"force_ocr":false,"ocr_engine":"easyocr","pdf_backend":"docling_parse","table_mode":"accurate","table_cell_matching":true,"pipeline":"standard","page_range":[1,9223372036854775807],"document_timeout":604800.0,"abort_on_error":false,"do_table_structure":true,"include_images":true,"images_scale":2.0,"md_page_break_placeholder":"","do_code_enrichment":false,"do_formula_enrichment":false,"do_picture_classification":false,"do_chart_extraction":false,"do_picture_description":false,"picture_description_area_threshold":0.05}
        /// </param>
        /// <param name="sources">
        /// List of input document sources to process.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="target">
        /// Specification for the type of output target.<br/>
        /// Default Value: {"kind":"inbody"}
        /// </param>
        /// <param name="chunkingOptions">
        /// Options specific to the chunker.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ChunkSourcesWithHierarchicalChunkerV1ChunkHierarchicalSourcePostAsBytesAsync(
            global::System.Collections.Generic.IList<global::DoclingServe.SourcesItem3> sources,
            global::DoclingServe.ConvertDocumentsRequestOptions? convertOptions = default,
            bool? includeConvertedDoc = default,
            global::DoclingServe.Target3? target = default,
            global::DoclingServe.HierarchicalChunkerOptions? chunkingOptions = default,
            global::DoclingServe.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}