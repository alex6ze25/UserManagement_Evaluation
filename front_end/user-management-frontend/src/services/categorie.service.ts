
import axios from 'axios';
import { CategorieDto, CreateCategorieDto, UpdateCategorieDto } from '../types/categorie.types';

const API_BASE_URL = 'https://localhost:7053/api/Categorie';

export const CategorieService = {
    getAll: async (): Promise<CategorieDto[]> => {
        const response = await axios.get<CategorieDto[]>(API_BASE_URL);
        return response.data;
    },

    getById: async (id: number): Promise<CategorieDto> => {
        const response = await axios.get<CategorieDto>(`${API_BASE_URL}/${id}`);
        return response.data;
    },

    create: async (dto: CreateCategorieDto): Promise<CategorieDto> => {
        const response = await axios.post<CategorieDto>(API_BASE_URL, dto);
        return response.data;
    },

    update: async (id: number, dto: UpdateCategorieDto): Promise<CategorieDto> => {
        const response = await axios.put<CategorieDto>(`${API_BASE_URL}/${id}`, dto);
        return response.data;
    },

    delete: async (id: number): Promise<void> => {
        await axios.delete(`${API_BASE_URL}/${id}`);
    }
};
