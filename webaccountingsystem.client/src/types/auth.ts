export interface TokenDto {
  accessToken: string
  refreshToken: string
}

export interface LoginDto {
  userName: string
  password: string
}

export interface LoginResponse {
  token: TokenDto
}
