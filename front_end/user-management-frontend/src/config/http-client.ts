// ============================================
// Fichier : src/config/http-client.ts
// ============================================

import axios, { AxiosInstance, AxiosError, InternalAxiosRequestConfig } from 'axios'

// Créer une instance Axios avec configuration de base
const httpClient: AxiosInstance = axios.create({
    baseURL: import.meta.env.VITE_API_BASE_URL, // Exemple : http://localhost:7053/api
    timeout: 30000,
    headers: {
        'Content-Type': 'application/json',
    },
})

// =====================
// Intercepteur de requête
// =====================
httpClient.interceptors.request.use(
    (config: InternalAxiosRequestConfig) => {
        const token = localStorage.getItem('accessToken')

        if (token && config.headers) {
            config.headers.Authorization = `Bearer ${token}`
        }

        // debug :
        console.log('🔒 Intercepteur requête - headers:', config.headers)

        return config
    },
    (error) => {
        return Promise.reject(error)
    }
)

// =====================
// Intercepteur de réponse
// =====================

let isRefreshing = false
let failedQueue: any[] = []

const processQueue = (error: any, token: string | null = null) => {
    failedQueue.forEach((prom) => {
        if (error) prom.reject(error)
        else prom.resolve(token)
    })
    failedQueue = []
}

httpClient.interceptors.response.use(
    (response) => response,

    async (error: AxiosError) => {
        const originalRequest = error.config as any

        if (error.response?.status === 401 && !originalRequest._retry) {
            if (isRefreshing) {
                return new Promise((resolve, reject) => {
                    failedQueue.push({ resolve, reject })
                })
                    .then((token) => {
                        originalRequest.headers['Authorization'] = 'Bearer ' + token
                        return httpClient(originalRequest)
                    })
                    .catch((err) => Promise.reject(err))
            }

            originalRequest._retry = true
            isRefreshing = true

            const refreshToken = localStorage.getItem('refreshToken')

            if (!refreshToken) {
                isRefreshing = false
                localStorage.clear()
                window.location.href = '/login'
                return Promise.reject(error)
            }

            try {
                const response = await axios.post(
                    `${import.meta.env.VITE_API_BASE_URL}/auth/refresh`,
                    { refreshToken }
                )

                const { accessToken, refreshToken: newRefreshToken } = response.data.data

                localStorage.setItem('accessToken', accessToken)
                localStorage.setItem('refreshToken', newRefreshToken)

                httpClient.defaults.headers.common['Authorization'] = 'Bearer ' + accessToken

                processQueue(null, accessToken)

                originalRequest.headers['Authorization'] = 'Bearer ' + accessToken
                return httpClient(originalRequest)
            } catch (refreshError) {
                processQueue(refreshError, null)
                localStorage.clear()
                window.location.href = '/login'
                return Promise.reject(refreshError)
            } finally {
                isRefreshing = false
            }
        }

        handleApiError(error)
        return Promise.reject(error)
    }
)

// =====================
// Gestion des erreurs
// =====================
const handleApiError = (error: AxiosError) => {
    if (error.response) {
        const status = error.response.status
        const data = error.response.data as any

        switch (status) {
            case 400:
                console.error('❌ Requête invalide:', data.message)
                break
            case 401:
                console.error('🔑 Non autorisé - Token invalide ou expiré')
                break
            case 403:
                console.error('🚫 Accès refusé - Permissions insuffisantes')
                break
            case 404:
                console.error('📭 Ressource non trouvée')
                break
            case 500:
                console.error('💥 Erreur serveur')
                break
            default:
                console.error(`⚠️ Erreur ${status}:`, data.message)
        }
    } else if (error.request) {
        console.error('📡 Pas de réponse du serveur - Vérifie ta connexion')
    } else {
        console.error('⚙️ Erreur de configuration:', error.message)
    }
}

// =====================
// Service pour les tokens
// =====================
export const authTokenService = {
    setTokens: (accessToken: string, refreshToken: string) => {
        localStorage.setItem('accessToken', accessToken)
        localStorage.setItem('refreshToken', refreshToken)
    },
    getAccessToken: (): string | null => localStorage.getItem('accessToken'),
    getRefreshToken: (): string | null => localStorage.getItem('refreshToken'),
    clearTokens: () => {
        localStorage.removeItem('accessToken')
        localStorage.removeItem('refreshToken')
        localStorage.removeItem('user')
    },
    isAuthenticated: (): boolean => !!localStorage.getItem('accessToken'),
}

// Export par défaut
export default httpClient
