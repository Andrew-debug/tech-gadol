import { useMutation } from "@tanstack/react-query";
import { enrichTrades } from "@/services/api";
import { EnrichmentResponse } from "@/types";

export function useEnrichTrades() {
  return useMutation<EnrichmentResponse, Error, File>({
    mutationFn: (file: File) => enrichTrades(file),
  });
}
