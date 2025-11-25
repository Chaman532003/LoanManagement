import { Button } from '../components/ui/button'
import { User, Home, Car, BookOpen, Building2, Gem, Heart, Globe, Zap, BarChart3, CreditCard, TrendingUp, Shield, MessageCircle, Smartphone, Languages, Calculator } from 'lucide-react'

interface LandingPageProps {
  onLogin: () => void
  onRegister: () => void
}

export function LandingPage({ onLogin, onRegister }: LandingPageProps) {

  return (
    <div className="min-h-screen bg-gradient-to-br from-[#F3F4F7] via-white to-[#E8EBF1]">
      {/* Header */}
      <header className="fixed top-0 w-full bg-white/80 backdrop-blur-md border-b border-gray-200 z-50">
        <div className="max-w-7xl mx-auto px-6 py-4 flex justify-between items-center">
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-xl bg-gradient-to-br from-[#3B82F6] to-[#1E3A8A] flex items-center justify-center shadow-lg">
              <span className="text-white font-bold text-xl">L</span>
            </div>
            <span className="text-xl font-bold bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] bg-clip-text text-transparent">LoanApp</span>
          </div>
          <div className="flex gap-3">
            <Button variant="outline" onClick={onLogin}>Login</Button>
            <Button onClick={onRegister} className="bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A]">Get Started</Button>
          </div>
        </div>
      </header>

      {/* Hero Section */}
      <section className="pt-32 pb-20 px-6">
        <div className="max-w-7xl mx-auto text-center">
          <h1 className="text-5xl md:text-6xl font-bold text-gray-900 mb-6">
            Your Financial Journey,<br />
            <span className="bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] bg-clip-text text-transparent">Simplified</span>
          </h1>
          <p className="text-xl text-gray-600 mb-8 max-w-2xl mx-auto">
            Apply for loans, track payments, and manage your finances all in one place. Fast approvals, transparent terms, and dedicated support.
          </p>
          <div className="flex gap-4 justify-center">
            <Button size="lg" onClick={onRegister} className="bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-lg px-8 py-6">
              Apply Now
            </Button>
            <Button size="lg" variant="outline" onClick={onLogin} className="text-lg px-8 py-6">
              Sign In
            </Button>
          </div>
        </div>
      </section>

      {/* Features Grid */}
      <section className="py-20 px-6 bg-white">
        <div className="max-w-7xl mx-auto">
          <h2 className="text-4xl font-bold text-center mb-4">Everything You Need</h2>
          <p className="text-gray-600 text-center mb-12">Powerful features to manage your loans effortlessly</p>
          
          <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-8">
            {[
              {
                icon: Zap,
                title: 'Quick Loan Application',
                description: 'Apply for multiple loan types in minutes with our streamlined application process'
              },
              {
                icon: BarChart3,
                title: 'Real-time Tracking',
                description: 'Monitor your application status and loan details in real-time with instant notifications'
              },
              {
                icon: CreditCard,
                title: 'Easy EMI Payments',
                description: 'Pay your EMIs securely online with multiple payment options and automatic reminders'
              },
              {
                icon: TrendingUp,
                title: 'Credit Score Monitoring',
                description: 'Track your credit score and get personalized tips to improve your financial health'
              },
              {
                icon: Shield,
                title: 'Secure & Private',
                description: 'Bank-grade security with encrypted data storage and secure authentication'
              },
              {
                icon: MessageCircle,
                title: '24/7 Support',
                description: 'Get help anytime with our dedicated support team through tickets and live chat'
              },
              {
                icon: Smartphone,
                title: 'Mobile Responsive',
                description: 'Access your account from any device with our fully responsive design'
              },
              {
                icon: Languages,
                title: 'Multi-language Support',
                description: 'Use the app in your preferred language with our internationalization support'
              },
              {
                icon: Calculator,
                title: 'Loan Calculator',
                description: 'Calculate EMIs and compare different loan options before applying'
              }
            ].map((feature, idx) => (
              <div key={idx} className="bg-gradient-to-br from-white to-[#F9FAFF] rounded-2xl p-6 border border-gray-100 hover:shadow-lg transition-shadow group">
                <div className="w-12 h-12 rounded-lg bg-gradient-to-br from-blue-500 to-blue-600 flex items-center justify-center mb-4 group-hover:scale-110 transition-transform">
                  <feature.icon className="w-6 h-6 text-white" />
                </div>
                <h3 className="text-xl font-bold mb-2">{feature.title}</h3>
                <p className="text-gray-600">{feature.description}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Loan Types */}
      <section className="py-20 px-6">
        <div className="max-w-7xl mx-auto">
          <h2 className="text-4xl font-bold text-center mb-4">Loan Types We Offer</h2>
          <p className="text-gray-600 text-center mb-12">Choose from a variety of loan options tailored to your needs</p>
          
          <div className="grid md:grid-cols-2 lg:grid-cols-4 gap-6">
            {[
              { 
                name: 'Personal Loan', 
                icon: User, 
                color: 'from-blue-500 to-blue-600',
                description: 'Quick funds for personal needs',
                features: ['No collateral', 'Fast approval', 'Flexible tenure']
              },
              { 
                name: 'Home Loan', 
                icon: Home, 
                color: 'from-blue-500 to-blue-600',
                description: 'Make your dream home a reality',
                features: ['Low interest rates', 'Long tenure', 'Tax benefits']
              },
              { 
                name: 'Car Loan', 
                icon: Car, 
                color: 'from-blue-500 to-blue-600',
                description: 'Drive your dream car today',
                features: ['Up to 90% funding', 'Quick processing', 'Competitive rates']
              },
              { 
                name: 'Education Loan', 
                icon: BookOpen, 
                color: 'from-blue-500 to-blue-600',
                description: 'Invest in your future education',
                features: ['Study abroad', 'Moratorium period', 'Tax deduction']
              },
              { 
                name: 'Business Loan', 
                icon: Building2, 
                color: 'from-blue-500 to-blue-600',
                description: 'Grow your business with capital',
                features: ['Working capital', 'Equipment finance', 'Expansion funding']
              },
              { 
                name: 'Gold Loan', 
                icon: Gem, 
                color: 'from-blue-500 to-blue-600',
                description: 'Instant cash against gold',
                features: ['Instant approval', 'Minimal documentation', 'Secure storage']
              },
              { 
                name: 'Medical Loan', 
                icon: Heart, 
                color: 'from-blue-500 to-blue-600',
                description: 'Healthcare financing made easy',
                features: ['Emergency funds', 'Cashless treatment', 'Quick disbursal']
              },
              { 
                name: 'Travel Loan', 
                icon: Globe, 
                color: 'from-blue-500 to-blue-600',
                description: 'Fund your dream vacation',
                features: ['Holiday packages', 'Flexible EMIs', 'Quick approval']
              }
            ].map((loan, idx) => (
              <div key={idx} className="bg-white rounded-2xl p-6 border border-gray-200 hover:shadow-xl transition-all hover:scale-105 group">
                <div className={`w-16 h-16 rounded-xl bg-gradient-to-br ${loan.color} flex items-center justify-center mb-4 shadow-lg group-hover:scale-110 transition-transform`}>
                  <loan.icon className="w-8 h-8 text-white" />
                </div>
                <h3 className="text-lg font-bold mb-2">{loan.name}</h3>
                <p className="text-gray-600 text-sm mb-3">{loan.description}</p>
                <ul className="space-y-1">
                  {loan.features.map((feature, featureIdx) => (
                    <li key={featureIdx} className="text-xs text-gray-500 flex items-center gap-1">
                      <span className="w-1 h-1 bg-gray-400 rounded-full"></span>
                      {feature}
                    </li>
                  ))}
                </ul>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* How It Works */}
      <section className="py-20 px-6 bg-gradient-to-br from-[#3B82F6] to-[#1E3A8A] text-white">
        <div className="max-w-7xl mx-auto">
          <h2 className="text-4xl font-bold text-center mb-4">How It Works</h2>
          <p className="text-blue-100 text-center mb-12">Get your loan in 4 simple steps</p>
          
          <div className="grid md:grid-cols-4 gap-8">
            {[
              { step: '1', title: 'Register', description: 'Create your account in seconds' },
              { step: '2', title: 'Complete KYC', description: 'Upload your documents for verification' },
              { step: '3', title: 'Apply', description: 'Choose loan type and submit application' },
              { step: '4', title: 'Get Approved', description: 'Receive funds in your account' }
            ].map((item, idx) => (
              <div key={idx} className="text-center">
                <div className="w-16 h-16 rounded-full bg-white/20 backdrop-blur-sm flex items-center justify-center text-2xl font-bold mx-auto mb-4">
                  {item.step}
                </div>
                <h3 className="text-xl font-bold mb-2">{item.title}</h3>
                <p className="text-blue-100">{item.description}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Stats */}
      <section className="py-20 px-6 bg-white">
        <div className="max-w-7xl mx-auto">
          <div className="grid md:grid-cols-4 gap-8 text-center">
            {[
              { number: '10K+', label: 'Happy Customers' },
              { number: '₹500Cr+', label: 'Loans Disbursed' },
              { number: '98%', label: 'Approval Rate' },
              { number: '24hrs', label: 'Quick Approval' }
            ].map((stat, idx) => (
              <div key={idx}>
                <div className="text-4xl font-bold bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] bg-clip-text text-transparent mb-2">
                  {stat.number}
                </div>
                <div className="text-gray-600">{stat.label}</div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="py-20 px-6">
        <div className="max-w-4xl mx-auto bg-gradient-to-br from-[#3B82F6] to-[#1E3A8A] rounded-3xl p-12 text-center text-white shadow-2xl">
          <h2 className="text-4xl font-bold mb-4">Ready to Get Started?</h2>
          <p className="text-xl text-blue-100 mb-8">Join thousands of satisfied customers and experience hassle-free lending</p>
          <Button size="lg" onClick={onRegister} className="bg-white text-[#3B82F6] hover:bg-gray-100 text-lg px-8 py-6">
            Apply for Loan Now
          </Button>
        </div>
      </section>

      {/* Footer */}
      <footer className="bg-gray-900 text-white py-12 px-6">
        <div className="max-w-7xl mx-auto text-center">
          <div className="flex items-center justify-center gap-3 mb-4">
            <div className="w-10 h-10 rounded-xl bg-gradient-to-br from-[#3B82F6] to-[#1E3A8A] flex items-center justify-center">
              <span className="text-white font-bold text-xl">L</span>
            </div>
            <span className="text-xl font-bold">LoanApp</span>
          </div>
          <p className="text-gray-400 mb-4">Your trusted partner in financial growth</p>
          <p className="text-gray-500 text-sm">© 2024 LoanApp. All rights reserved.</p>
        </div>
      </footer>
    </div>
  )
}
