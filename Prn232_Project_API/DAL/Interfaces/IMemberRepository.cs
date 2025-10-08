using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IMemberRepository
    {
        Task<Member?> GetByEmailAsync(string email);
        Task<Member?> GetByIdAsync(int memberId);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneExistsAsync(string phone);
        Task<Member> CreateAsync(Member member);
        Task<MemberAuth> CreateAuthAsync(MemberAuth memberAuth);
        Task<MemberProfile> CreateProfileAsync(MemberProfile memberProfile);
        Task SaveChangesAsync();
    }
}
