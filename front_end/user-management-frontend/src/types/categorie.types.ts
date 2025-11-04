
export interface CategorieDto {
    id: number;
    nom: string;
    description?: string;
    dateCreation: string; 
}

export interface CreateCategorieDto {
    nom: string;
    description?: string;
}

export interface UpdateCategorieDto {
    nom?: string;
    description?: string;
}
