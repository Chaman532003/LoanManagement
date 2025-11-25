import axiosInstance from '../config/axios'

export const documentApi = {
  // Get pending documents for verification
  getPendingDocuments: async () => {
    const response = await axiosInstance.get('/document/pending')
    return response.data
  },

  // Download document by ID
  downloadDocument: async (documentId: number, documentType: string) => {
    try {
      const response = await axiosInstance.get(`/document/download/${documentId}`, {
        responseType: 'blob'
      })
      
      // Create blob URL and trigger download
      const url = window.URL.createObjectURL(new Blob([response.data]))
      const link = document.createElement('a')
      link.href = url
      
      // Get file extension from response headers or default to pdf
      const contentDisposition = response.headers['content-disposition']
      let filename = `${documentType}_${documentId}.pdf`
      
      if (contentDisposition) {
        const filenameMatch = contentDisposition.match(/filename="(.+)"/)
        if (filenameMatch) {
          filename = filenameMatch[1]
        }
      }
      
      link.setAttribute('download', filename)
      document.body.appendChild(link)
      link.click()
      link.remove()
      window.URL.revokeObjectURL(url)
      
      return true
    } catch (error) {
      console.error('Download failed:', error)
      throw error
    }
  },

  // Verify document (approve/reject)
  verifyDocument: async (documentId: number, status: string) => {
    const response = await axiosInstance.post('/document/verify', {
      documentId,
      status
    })
    return response.data
  }
}