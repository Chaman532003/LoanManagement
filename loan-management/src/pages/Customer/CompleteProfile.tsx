import { useState, useEffect } from 'react'
import { toast } from 'react-toastify'
import { profileApi } from '../../api/profileApi'
import { useDashboardStore } from '../../store/zustand/dashboardStore'
import { axiosInstance } from '../../config/axios'

export function CompleteProfile({ onClose, onUpdate }: { onClose: () => void; onUpdate?: () => void }) {
  const { refreshCibilScore } = useDashboardStore()
  const [formData, setFormData] = useState({
    firstName: '', lastName: '', fatherName: '', gender: '', dateOfBirth: '', address: '', city: '', state: '', pinCode: '',
    email: '', phoneNumber: '', employmentType: '', companyName: '', designation: '', monthlySalary: '',
    accountNumber: '', ifscCode: '', bankName: '', accountHolderName: '', accountType: ''
  })
  const [profilePhoto, setProfilePhoto] = useState<File | null>(null)
  const [photoPreview, setPhotoPreview] = useState<string>('')
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [isEditMode, setIsEditMode] = useState(false)
  const [isComplete, setIsComplete] = useState(false)

  useEffect(() => {
    loadProfile()
    checkCompletion()
  }, [])

  const checkCompletion = async () => {
    try {
      const res = await axiosInstance.get('/user/profile/completion')
      const data = res.data
      setIsComplete(data.percentage === 100)
      setIsEditMode(data.percentage !== 100)
    } catch (error) {
    }
  }

  const loadProfile = async () => {
    try {
      const res = await axiosInstance.get('/user/profile')
      const data = res.data
        setFormData({
          firstName: data.firstName || '',
          lastName: data.lastName || '',
          fatherName: data.fatherName || '',
          gender: data.gender || '',
          dateOfBirth: data.dateOfBirth ? data.dateOfBirth.split('T')[0] : '',
          address: data.address || '',
          city: data.city || '',
          state: data.state || '',
          pinCode: data.pinCode || '',
          email: data.email || '',
          phoneNumber: data.phoneNumber || '',
          employmentType: data.employmentType || '',
          companyName: data.companyName || '',
          designation: data.designation || '',
          monthlySalary: data.monthlySalary?.toString() || '',
          accountNumber: '', ifscCode: '', bankName: '', accountHolderName: '', accountType: ''
        })
        
        axiosInstance.get('/bankaccount/list')
          .then(r => r.data)
          .then(accounts => {
            if (accounts && accounts.length > 0) {
              const primary = accounts.find((a: any) => a.isPrimary) || accounts[0]
              setFormData((prev: any) => ({
                ...prev,
                accountNumber: primary.accountNumber || '',
                ifscCode: primary.ifscCode || '',
                bankName: primary.bankName || '',
                accountHolderName: primary.accountHolderName || '',
                accountType: primary.accountType || ''
              }))
            }
          })
          .catch(() => {})
      if (data.profilePhoto) {
        setPhotoPreview(`data:image/jpeg;base64,${data.profilePhoto}`)
      }
    } catch (error) {
    } finally {
      setLoading(false)
    }
  }

  const calculateProgress = () => {
    
    let filled = 3 
    
    if (formData.lastName?.trim()) filled++
    if (formData.fatherName?.trim()) filled++
    if (formData.gender?.trim()) filled++
    if (formData.dateOfBirth?.trim()) filled++
    if (formData.address?.trim()) filled++
    if (formData.city?.trim()) filled++
    if (formData.state?.trim()) filled++
    if (formData.pinCode?.trim()) filled++
    if (formData.employmentType?.trim()) filled++
    
    return Math.round((filled / 12) * 100)
  }

  const validateField = (field: string, value: string) => {
    if (field === 'pinCode' && value && !/^[1-9][0-9]{5}$/.test(value)) {
      return 'Pin code must be 6 digits starting with 1-9'
    }
    if (field === 'dateOfBirth' && value) {
      const age = new Date().getFullYear() - new Date(value).getFullYear()
      if (age < 18) return 'You must be at least 18 years old'
      if (age > 100) return 'Invalid date of birth'
    }
    if (field === 'ifscCode' && value && !/^[A-Z]{4}0[A-Z0-9]{6}$/.test(value)) {
      return 'Invalid IFSC code format'
    }
    if (field === 'accountNumber' && value && (value.length < 9 || value.length > 18)) {
      return 'Account number must be 9-18 digits'
    }
    return null
  }

  const handleChange = (field: string, value: string) => {
    setFormData({ ...formData, [field]: value })
  }

  const handlePhotoChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0]
    if (file) {
      if (file.size > 2 * 1024 * 1024) {
        toast.error('Photo size must be less than 2MB')
        return
      }
      setProfilePhoto(file)
      const reader = new FileReader()
      reader.onloadend = () => setPhotoPreview(reader.result as string)
      reader.readAsDataURL(file)
    }
  }

  const handleSave = async () => {
    const errors: string[] = []
    
    // If profile was complete and user is editing, require all fields to be filled
    if (isComplete && isEditMode) {
      const requiredFields = [
        { key: 'lastName', label: 'Last Name' },
        { key: 'fatherName', label: "Father's Name" },
        { key: 'gender', label: 'Gender' },
        { key: 'dateOfBirth', label: 'Date of Birth' },
        { key: 'address', label: 'Address' },
        { key: 'city', label: 'City' },
        { key: 'state', label: 'State' },
        { key: 'pinCode', label: 'Pin Code' },
        { key: 'employmentType', label: 'Employment Type' }
      ]
      
      requiredFields.forEach(field => {
        const value = formData[field.key as keyof typeof formData]
        if (!value || !value.toString().trim()) {
          errors.push(`${field.label} is required`)
        }
      })
      
      if (errors.length > 0) {
        toast.error('All fields must be filled when profile is complete')
        errors.forEach(err => toast.error(err))
        return
      }
    }
    
    Object.entries(formData).forEach(([key, value]) => {
      if (value && value.toString().trim()) {
        const error = validateField(key, value)
        if (error) errors.push(error)
      }
    })

    if (errors.length > 0) {
      errors.forEach(err => toast.error(err))
      return
    }

    setSaving(true)
    try {
      const formDataToSend = new FormData()
      
      const bankFields = ['accountNumber', 'ifscCode', 'bankName', 'accountHolderName', 'accountType']
      const excludeFields = ['firstName', 'email', 'phoneNumber', ...bankFields]
      
      Object.entries(formData).forEach(([key, value]) => {
        if (excludeFields.includes(key)) return
        // Send if value exists and is not empty string (allow 0 for numbers)
        if (value !== null && value !== undefined && value.toString().trim() !== '') {
          formDataToSend.append(key, value.toString().trim())
        }
      })
      
      if (profilePhoto) {
        formDataToSend.append('profilePhoto', profilePhoto)
      }
      
      for (let [key, value] of formDataToSend.entries()) {
      }
      
      await axiosInstance.put('/user/profile/complete', formDataToSend, {
        headers: { 'Content-Type': 'multipart/form-data' }
      })
      
      // Validate bank account fields - either all filled or all empty
      const bankFieldsFilled = [
        formData.accountNumber?.trim(),
        formData.ifscCode?.trim(),
        formData.bankName?.trim(),
        formData.accountHolderName?.trim()
      ].filter(Boolean).length
      
      if (bankFieldsFilled > 0 && bankFieldsFilled < 4) {
        toast.error('Please fill all bank account fields or leave them empty')
        setSaving(false)
        return
      }
      
      // Save bank account if all fields provided
      if (formData.accountNumber && formData.ifscCode && formData.bankName && formData.accountHolderName) {
        try {
          // Check if bank account already exists
          const listRes = await axiosInstance.get('/bankaccount/list')
          const existingAccounts = listRes.data || []
          
          if (existingAccounts.length > 0) {
            // Update existing account - delete old and add new
            for (const acc of existingAccounts) {
              const delRes = await axiosInstance.delete(`/bankaccount/${acc.id}`)
            }
          }
          
          // Add new bank account
          const payload = {
            accountNumber: formData.accountNumber,
            ifscCode: formData.ifscCode,
            bankName: formData.bankName,
            accountHolderName: formData.accountHolderName,
            accountType: 0  // 0 = Savings enum value
          }
          
          const bankRes = await axiosInstance.post('/bankaccount/add', payload)
          
          toast.success('Bank account saved successfully')
        } catch (error) {
          toast.error('Error saving bank account')
        }
      }
      
      toast.success('Profile updated successfully!')
      await checkCompletion()
      if (onUpdate) onUpdate()
      
      // Refresh CIBIL score if monthly salary was updated
      if (formData.monthlySalary) {
        refreshCibilScore()
      }
      
      setIsEditMode(false)
      onClose()
    } catch (error: any) {
      toast.error(error.message || 'Failed to update profile')
    } finally {
      setSaving(false)
    }
  }

  if (loading) return null

  const progress = calculateProgress()

  return (
    <div className="fixed inset-0 bg-black/70 backdrop-blur-md flex items-center justify-center z-50 p-4 animate-fadeIn">
      <div className="w-full max-w-4xl max-h-[95vh] flex flex-col bg-white rounded-3xl shadow-2xl animate-slideUp overflow-hidden">
        {/* Header */}
        <div className="flex-shrink-0 bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-white p-8 rounded-t-3xl">
          <div className="flex justify-between items-center mb-6">
            <div>
              <h2 className="text-3xl font-bold tracking-tight">Complete Your Profile</h2>
              <p className="text-white/80 text-sm mt-2">Fill in your details to unlock all features</p>
            </div>
            <div className="flex items-center gap-4">
              <div className="text-right">
                <div className="text-3xl font-bold">{progress}%</div>
                <div className="text-xs text-white/70">Complete</div>
              </div>
              <button onClick={onClose} className="text-white/70 hover:text-white text-2xl w-10 h-10 flex items-center justify-center rounded-full hover:bg-white/10 transition-all">×</button>
            </div>
          </div>
          
          {/* Progress Bar */}
          <div className="h-2 bg-white/20 rounded-full overflow-hidden">
            <div className="h-full bg-white transition-all duration-700 ease-out rounded-full shadow-lg" style={{ width: `${progress}%` }} />
          </div>
        </div>

        {/* Form */}
        <div className="flex-1 overflow-y-auto p-8 space-y-8 scrollbar-thin scrollbar-thumb-purple-300 scrollbar-track-transparent hover:scrollbar-thumb-purple-400">
          {/* Personal Info */}
          <Section title="Personal Information" icon="👤">
            {/* Profile Photo */}
            <div className="flex items-center gap-6 mb-6 pb-6 border-b border-gray-100">
              <div className="relative">
                <div className="w-24 h-24 rounded-full overflow-hidden bg-gradient-to-br from-blue-100 to-pink-100 flex items-center justify-center">
                  {photoPreview ? (
                    <img src={photoPreview} alt="Profile" className="w-full h-full object-cover" />
                  ) : (
                    <span className="text-4xl">📷</span>
                  )}
                </div>
              </div>
              <div className="flex-1">
                <label className="block text-sm font-semibold text-gray-500 mb-3">Profile Photo</label>
                <input
                  type="file"
                  accept="image/*"
                  onChange={handlePhotoChange}
                  className="block w-full text-sm text-gray-500 file:mr-4 file:py-3 file:px-6 file:rounded-xl file:border-0 file:text-sm file:font-semibold file:bg-blue-50 file:text-purple-700 hover:file:bg-blue-100 file:cursor-pointer cursor-pointer"
                />
                <p className="text-xs text-gray-400 mt-2">Max size: 2MB. Formats: JPG, PNG</p>
              </div>
            </div>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <Field label="First Name" value={formData.firstName} onChange={(v: string) => handleChange('firstName', v)} disabled />
              <Field label="Last Name" value={formData.lastName} onChange={(v: string) => handleChange('lastName', v)} readOnly={isComplete && !isEditMode} />
              <Field label="Father's Name" value={formData.fatherName} onChange={(v: string) => handleChange('fatherName', v)} readOnly={isComplete && !isEditMode} />
              <Select label="Gender" value={formData.gender} onChange={(v: string) => handleChange('gender', v)} options={['Male', 'Female', 'Other']} disabled={isComplete && !isEditMode} />
              <Field label="Date of Birth" type="date" value={formData.dateOfBirth} onChange={(v: string) => handleChange('dateOfBirth', v)} readOnly={isComplete && !isEditMode} />
              <Field label="Email" type="email" value={formData.email} onChange={(v: string) => handleChange('email', v)} disabled />
              <Field label="Phone Number" value={formData.phoneNumber} onChange={(v: string) => handleChange('phoneNumber', v)} maxLength={10} readOnly={isComplete && !isEditMode} />
            </div>
          </Section>

          {/* Address */}
          <Section title="Address Details" icon="🏠">
            <Field label="Address" value={formData.address} onChange={(v: string) => handleChange('address', v)} readOnly={isComplete && !isEditMode} />
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mt-4">
              <Field label="City" value={formData.city} onChange={(v: string) => handleChange('city', v)} readOnly={isComplete && !isEditMode} />
              <Field label="State" value={formData.state} onChange={(v: string) => handleChange('state', v)} readOnly={isComplete && !isEditMode} />
              <Field label="Pin Code" value={formData.pinCode} onChange={(v: string) => handleChange('pinCode', v)} maxLength={6} readOnly={isComplete && !isEditMode} />
            </div>
          </Section>

          {/* Employment */}
          <Section title="Employment Details" icon="💼">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <Select label="Employment Type" value={formData.employmentType} onChange={(v: string) => handleChange('employmentType', v)} options={['Government', 'PrivateMNC', 'PrivateLocal', 'SelfEmployed', 'Freelancer', 'Student', 'Unemployed']} disabled={isComplete && !isEditMode} />
              <Field label="Company Name" value={formData.companyName} onChange={(v: string) => handleChange('companyName', v)} readOnly={isComplete && !isEditMode} />
              <Field label="Designation" value={formData.designation} onChange={(v: string) => handleChange('designation', v)} readOnly={isComplete && !isEditMode} />
              <Field label="Monthly Salary (₹)" type="number" value={formData.monthlySalary} onChange={(v: string) => handleChange('monthlySalary', v)} readOnly={isComplete && !isEditMode} />
            </div>
          </Section>

          {/* Bank Details */}
          <Section title="Bank Account Details" icon="🏦">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <Field label="Account Number" value={formData.accountNumber} onChange={(v: string) => handleChange('accountNumber', v)} maxLength={18} readOnly={false} />
              <Field label="IFSC Code" value={formData.ifscCode} onChange={(v: string) => handleChange('ifscCode', v.toUpperCase())} maxLength={11} placeholder="SBIN0001234" readOnly={false} />
              <div>
                <label className="block text-sm font-semibold text-gray-500 mb-3">Bank Name</label>
                <select
                  value={formData.bankName}
                  onChange={e => handleChange('bankName', e.target.value)}
                  className="w-full px-5 py-4 border border-gray-200 rounded-2xl text-[#1E1E2F] focus:border-[#3B82F6] focus:ring-4 focus:ring-blue-100 transition-all outline-none hover:border-gray-300 bg-white"
                >
                  <option value="">Select Bank Name</option>
                  {['State Bank of India', 'HDFC Bank', 'ICICI Bank', 'Axis Bank', 'Kotak Mahindra Bank', 'Punjab National Bank', 'Bank of Baroda', 'Canara Bank', 'Union Bank of India', 'Bank of India', 'Indian Bank', 'Central Bank of India', 'IDBI Bank', 'UCO Bank', 'Indian Overseas Bank', 'Punjab & Sind Bank', 'Bank of Maharashtra', 'Yes Bank', 'IndusInd Bank', 'Federal Bank', 'IDFC First Bank', 'RBL Bank', 'South Indian Bank', 'Karur Vysya Bank', 'City Union Bank', 'Jammu & Kashmir Bank', 'DCB Bank', 'Bandhan Bank'].map(bank => (
                    <option key={bank} value={bank}>{bank}</option>
                  ))}
                </select>
              </div>
              <Field label="Account Holder Name" value={formData.accountHolderName} onChange={(v: string) => handleChange('accountHolderName', v)} readOnly={false} />
            </div>
          </Section>

          {/* Actions */}
          <div className="flex gap-4 pt-6 pb-2">
            {isComplete && !isEditMode ? (
              <>
                <button onClick={onClose} className="flex-1 px-8 py-4 border-2 border-gray-200 text-[#1E1E2F] rounded-2xl font-semibold hover:border-gray-300 hover:bg-gray-50 transition-all">
                  Close
                </button>
                <button onClick={() => setIsEditMode(true)} className="flex-1 px-8 py-4 bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-white rounded-2xl font-semibold hover:shadow-xl hover:scale-[1.02] transition-all">
                  Edit Profile
                </button>
              </>
            ) : (
              <>
                <button onClick={onClose} className="flex-1 px-8 py-4 border-2 border-gray-200 text-[#1E1E2F] rounded-2xl font-semibold hover:border-gray-300 hover:bg-gray-50 transition-all">
                  Cancel
                </button>
                <button onClick={handleSave} disabled={saving} className="flex-1 px-8 py-4 bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-white rounded-2xl font-semibold hover:shadow-xl hover:scale-[1.02] transition-all disabled:opacity-50 disabled:hover:scale-100">
                  {saving ? 'Saving...' : 'Save Profile'}
                </button>
              </>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}

function Section({ title, icon, children }: { title: string; icon: string; children: React.ReactNode }) {
  return (
    <div className="border border-gray-100 rounded-3xl p-8 bg-white hover:border-gray-200 transition-all">
      <h3 className="text-xl font-bold text-[#1E1E2F] mb-6 flex items-center gap-3">
        <span className="text-3xl">{icon}</span>
        {title}
      </h3>
      {children}
    </div>
  )
}

function Field({ label, type = 'text', value, onChange, placeholder, maxLength, disabled, readOnly }: any) {
  return (
    <div>
      <label className="block text-sm font-semibold text-gray-500 mb-3">{label}</label>
      <input
        type={type}
        value={value}
        onChange={e => onChange(e.target.value)}
        placeholder={placeholder}
        maxLength={maxLength}
        disabled={disabled}
        readOnly={readOnly}
        className="w-full px-5 py-4 border border-gray-200 rounded-2xl text-[#1E1E2F] focus:border-[#3B82F6] focus:ring-4 focus:ring-blue-100 transition-all outline-none disabled:bg-gray-50 disabled:text-gray-400 hover:border-gray-300 read-only:bg-gray-50 read-only:cursor-not-allowed"
      />
    </div>
  )
}

function Select({ label, value, onChange, options, disabled }: any) {
  return (
    <div>
      <label className="block text-sm font-semibold text-gray-500 mb-3">{label}</label>
      <select
        value={value}
        onChange={e => onChange(e.target.value)}
        disabled={disabled}
        className="w-full px-5 py-4 border border-gray-200 rounded-2xl text-[#1E1E2F] focus:border-[#3B82F6] focus:ring-4 focus:ring-blue-100 transition-all outline-none hover:border-gray-300 bg-white disabled:bg-gray-50 disabled:cursor-not-allowed"
      >
        <option value="">Select {label}</option>
        {options.map((opt: string) => (
          <option key={opt} value={opt}>{opt}</option>
        ))}
      </select>
    </div>
  )
}
