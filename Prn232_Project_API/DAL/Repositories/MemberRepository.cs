using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly VehicleBatteryMarketDbContext _context;

        public MemberRepository(VehicleBatteryMarketDbContext context)
        {
            _context = context;
        }

        public async Task<Member?> GetByEmailAsync(string email)
        {
            return await _context.Members
                .Include(m => m.MemberAuth)
                .Include(m => m.MemberProfile)
                .FirstOrDefaultAsync(m => m.Email == email);
        }

        public async Task<Member?> GetByIdAsync(int memberId)
        {
            return await _context.Members
                .Include(m => m.MemberAuth)
                .Include(m => m.MemberProfile)
                .FirstOrDefaultAsync(m => m.MemberId == memberId);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Members.AnyAsync(m => m.Email == email);
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return await _context.Members.AnyAsync(m => m.Phone == phone);
        }

        public async Task<Member> CreateAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<MemberAuth> CreateAuthAsync(MemberAuth memberAuth)
        {
            _context.MemberAuths.Add(memberAuth);
            await _context.SaveChangesAsync();
            return memberAuth;
        }

        public async Task<MemberProfile> CreateProfileAsync(MemberProfile memberProfile)
        {
            _context.MemberProfiles.Add(memberProfile);
            await _context.SaveChangesAsync();
            return memberProfile;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
