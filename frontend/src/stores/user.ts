import { defineStore } from 'pinia'
import { login as apiLogin } from '../api/auth'

export interface UserInfo {
  userId: string
  username: string
  displayName: string
  role: string
  teamId?: number | null
}

export const useUserStore = defineStore('user', {
  state: () => ({
    token: localStorage.getItem('hk_bim_token') || '',
    user: JSON.parse(localStorage.getItem('hk_bim_user') || 'null') as UserInfo | null
  }),
  getters: {
    role: (state) => state.user?.role || '',
    displayName: (state) => state.user?.displayName || '',
    userId: (state) => state.user?.userId || '',
    isLoggedIn: (state) => !!state.token
  },
  actions: {
    async login(username: string, password: string) {
      const res = await apiLogin(username, password)
      this.token = res.token
      this.user = res.user
      localStorage.setItem('hk_bim_token', res.token)
      localStorage.setItem('hk_bim_user', JSON.stringify(res.user))
    },
    logout() {
      this.token = ''
      this.user = null
      localStorage.removeItem('hk_bim_token')
      localStorage.removeItem('hk_bim_user')
    }
  }
})
