import { create } from 'zustand'
import { ProfileCompletion } from '../../types'

interface ProfileStore {
  profileCompletion: ProfileCompletion
  profilePhoto: string
  setProfileCompletion: (completion: ProfileCompletion) => void
  setProfilePhoto: (photo: string) => void
}

export const useProfileStore = create<ProfileStore>((set) => ({
  profileCompletion: { percentage: 0, filled: 0, total: 0, isComplete: false },
  profilePhoto: '',
  setProfileCompletion: (completion) => set({ profileCompletion: completion }),
  setProfilePhoto: (photo) => set({ profilePhoto: photo }),
}))
