import httpClient from '@/config/http-client'

// Test simple : endpoint existant
httpClient.get('/auth/test')
    .then(response => {
        console.log('✅ Succès:', response.data)
    })
    .catch(error => {
        console.error('❌ Erreur:', error)
    })

// Test 2 : endpoint inexistant
httpClient.get('/endpoint-inexistant')
    .catch(error => {
        console.error('⚠️ Erreur attendue (404):', error)
    })
