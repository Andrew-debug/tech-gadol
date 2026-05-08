"use client";

import { useState } from "react";
import { CSVPreview } from "./EnrichmentForm/CSVPreview";
import { FileUploadArea } from "./EnrichmentForm/FileUploadArea";
import { SuccessState } from "./EnrichmentForm/SuccessState";
import { Loader } from "./Loader";
import { validateAndPreviewCSV, isValidCSVFile } from "@/utils/csv";
import {
  handleDragEnter,
  handleDragLeave,
  handleDragOver,
  extractFileFromDrop,
} from "@/utils/drag-drop";
import { getDownloadUrl } from "@/services/api";
import { CSVPreview as CSVPreviewType } from "@/types";
import { useEnrichTrades } from "@/hooks/useEnrichTrades";

export default function Main() {
  const [file, setFile] = useState<File | null>(null);
  const [preview, setPreview] = useState<CSVPreviewType | null>(null);
  const [dragActive, setDragActive] = useState(false);
  const [previewError, setPreviewError] = useState<string | null>(null);
  const [isProcessing, setIsProcessing] = useState(false);

  const mutation = useEnrichTrades();
  const response = mutation.data;
  const isLoading = mutation.isPending;
  const error = mutation.error?.message;

  const handleFileSelect = async (selectedFile: File) => {
    setFile(selectedFile);
    setPreviewError(null);
    setIsProcessing(true);
    try {
      const csvPreview = await validateAndPreviewCSV(selectedFile);
      setPreview(csvPreview);
    } finally {
      setIsProcessing(false);
    }
  };

  const handleDrag = (e: React.DragEvent, entering: boolean) => {
    if (entering) {
      handleDragEnter(e);
      setDragActive(true);
    } else {
      handleDragLeave(e);
      setDragActive(false);
    }
  };

  const handleDrop = async (e: React.DragEvent) => {
    handleDragOver(e);
    setDragActive(false);

    const droppedFile = extractFileFromDrop(e);
    if (!droppedFile) return;

    if (isValidCSVFile(droppedFile)) {
      await handleFileSelect(droppedFile);
    } else {
      setPreviewError("Please drop a CSV file");
    }
  };

  const handleUpload = () => {
    if (!file || !preview?.valid) return;
    mutation.mutate(file);
  };

  const handleDownload = () => {
    if (!response) return;
    window.location.href = getDownloadUrl(response.downloadUrl);
  };

  const handleReset = () => {
    setFile(null);
    setPreview(null);
    mutation.reset();
  };

  return (
    <main className="min-h-screen bg-linear-to-br from-slate-50 to-slate-100 p-8">
      <div className="max-w-4xl mx-auto">
        <div className="mb-8">
          <h1 className="text-3xl font-bold text-slate-900 mb-2">
            Trade Data Enricher
          </h1>
          <p className="text-slate-600">
            Upload trade data to enrich it with product information
          </p>
        </div>

        {!response ? (
          <div className="bg-white rounded-lg shadow-lg p-8">
            {isProcessing ? (
              <Loader message="Processing file..." />
            ) : (
              <>
                <FileUploadArea
                  isDragActive={dragActive}
                  onFileSelect={handleFileSelect}
                  onDragEnter={(e) => handleDrag(e, true)}
                  onDragLeave={(e) => handleDrag(e, false)}
                  onDragOver={handleDragOver}
                  onDrop={handleDrop}
                />

                {preview && (
                  <div className="mt-6">
                    <CSVPreview
                      preview={preview}
                      isLoading={isLoading}
                      onUpload={handleUpload}
                    />
                  </div>
                )}

                {previewError && (
                  <div className="mt-6 p-4 bg-red-50 border border-red-200 rounded-lg">
                    <p className="text-red-800">
                      <strong>Error:</strong> {previewError}
                    </p>
                  </div>
                )}

                {error && (
                  <div className="mt-6 p-4 bg-red-50 border border-red-200 rounded-lg">
                    <p className="text-red-800">
                      <strong>Error:</strong> {error}
                    </p>
                  </div>
                )}
              </>
            )}
          </div>
        ) : (
          <SuccessState
            response={response}
            onDownload={handleDownload}
            onReset={handleReset}
          />
        )}
      </div>
    </main>
  );
}
