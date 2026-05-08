export interface DragState {
  isDragActive: boolean;
}

export function handleDragEnter(e: React.DragEvent): boolean {
  e.preventDefault();
  e.stopPropagation();
  return true;
}

export function handleDragLeave(e: React.DragEvent): boolean {
  e.preventDefault();
  e.stopPropagation();
  return false;
}

export function handleDragOver(e: React.DragEvent): void {
  e.preventDefault();
  e.stopPropagation();
}

export function extractFileFromDrop(e: React.DragEvent): File | null {
  e.preventDefault();
  e.stopPropagation();

  if (e.dataTransfer.files && e.dataTransfer.files[0]) {
    return e.dataTransfer.files[0];
  }
  return null;
}
